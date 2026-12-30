namespace Afov.Metabolism.Client.Natives;

using static CitizenFX.Core.Native.API;

internal static class Crosshair
{
    private const float DotSize = 0.004f;
    private const float OutlineSize = 0.007f;
    private const float ScreenCenter = 0.5f;
    private const int Black = 0;
    private const int White = 255;
    private const int Opacity = 220;


    /// Drawn for one frame: ccall it on every frame
    public static void Draw()
    {
        DrawSquare(OutlineSize, Black);
        DrawSquare(DotSize, White);
    }

    private static void DrawSquare(float size, int shade)
    {
        DrawRect(ScreenCenter, ScreenCenter, size / GetAspectRatio(false), size,
            shade, shade, shade, Opacity);
    }
}
