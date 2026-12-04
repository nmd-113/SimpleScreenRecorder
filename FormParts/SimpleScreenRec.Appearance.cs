using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    public partial class ScreenRecorder
    {
        private void ApplyUiAppearance()
        {
            EmbeddedFont.Apply(this);

            contextMenuStrip.Font = EmbeddedFont.Resolve(contextMenuStrip.Font);
            foreach (ToolStripItem item in contextMenuStrip.Items)
                item.Font = EmbeddedFont.Resolve(item.Font);
        }
    }
}
