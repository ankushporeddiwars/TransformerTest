namespace Transformer
{
    internal class MenuRenderer : ToolStripProfessionalRenderer
    {
        public MenuRenderer() : base(new MenuColorTable()) { }
    }

    internal class MenuColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected            => Color.FromArgb(37, 99, 235);
        public override Color MenuItemBorder              => Color.Transparent;
        public override Color MenuBorder                  => Color.FromArgb(30, 41, 59);
        public override Color ToolStripDropDownBackground => Color.FromArgb(15, 23, 42);
        public override Color ImageMarginGradientBegin    => Color.FromArgb(15, 23, 42);
        public override Color ImageMarginGradientMiddle   => Color.FromArgb(15, 23, 42);
        public override Color ImageMarginGradientEnd      => Color.FromArgb(15, 23, 42);
    }
}
