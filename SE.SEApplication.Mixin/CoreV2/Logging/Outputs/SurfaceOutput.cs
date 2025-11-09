using Sandbox.ModAPI.Ingame;

namespace IngameScript
{
    public class SurfaceOutput : ILogOutput
    {
        private readonly IMyTextSurface _surface;

        public SurfaceOutput(IMyTextSurface surface)
        {
            _surface = surface;
            if (_surface != null)
            {
                _surface.ContentType = VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;
                _surface.WriteText("", false);
            }
        }

        public void Write(string message)
        {
            _surface?.WriteText(message + "\n", true);
        }

        public void Clear()
        {
            _surface?.WriteText("", false);
        }
    }
}