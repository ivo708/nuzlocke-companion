namespace BxnnyLocke
{
    public interface IGachaCapa
    {
        bool Visible { get; set; }
        void Draw(SkiaSharp.SKCanvas canvas);
    }
}