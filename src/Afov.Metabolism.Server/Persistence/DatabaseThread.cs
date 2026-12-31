using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

using Afov.Metabolism.Core.Common;

using CitizenFX.Core;

using Npgsql;

namespace Afov.Metabolism.Server.Persistence;


/// The whole game runs on one thread. The database has its own, so that a slow query never freezes the game.
/// Requests are handled one at a time, in the order they were sent.
internal sealed class DatabaseThread
{
    private const int DeliveryIntervalMilliseconds = 100;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(10);

    private readonly BlockingCollection<Action> _requests = [];
    private readonly ConcurrentQueue<Action> _answers = [];
    private readonly ManualResetEventSlim _stopping = new();
    private readonly ILogger _logger;
    private readonly Thread _thread;


    public DatabaseThread(ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _thread = new Thread(HandleRequests) { IsBackground = true, Name = "Metabolism database" };
        _thread.Start();
    }

    ///Queues a request and an action to process its answer.The type of answer produced by the request.The function that produces the answer.The action that handles the answer.
    public void Send<TAnswer>(Func<TAnswer> request, Action<TAnswer> onAnswer)
    {
        _requests.Add(() =>
        {
            TAnswer answer = request();
            _answers.Enqueue(() => onAnswer(answer));
        });
    }

    /// For a request without an answer
    public void Send(Action request)
    {
        _requests.Add(request);
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(DeliveryIntervalMilliseconds);
        DeliverAnswers();
    }

    /// Waits for the requests already sent, but no longer than the timeout
    public void Stop(TimeSpan timeout)
    {
        _requests.CompleteAdding();
        _stopping.Set();
        _thread.Join(timeout);

        DeliverAnswers();
    }

    private void DeliverAnswers()
    {
        while (_answers.TryDequeue(out Action? answer))
            answer();
    }

    private void HandleRequests()
    {
        foreach (Action request in _requests.GetConsumingEnumerable())
            Handle(request);
    }

    private void Handle(Action request)
    {
        while (true)
        {
            try
            {
                request();
                return;
            }
            catch (NpgsqlException exception) when (exception.IsTransient && !_stopping.IsSet)
            {
                _answers.Enqueue(() => _logger.Warning($"Database unreachable, next try in {RetryDelay.TotalSeconds} s: {exception.Message}"));
                _stopping.Wait(RetryDelay);
            }
            catch (Exception exception)
            {
                _answers.Enqueue(() => _logger.Error("Database request failed", exception));
                return;
            }
        }
    }
}