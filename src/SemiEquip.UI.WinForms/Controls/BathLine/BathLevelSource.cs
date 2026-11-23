namespace SemiEquip.UI.WinForms.Controls
{
    /// <summary>
    /// Data source used to draw the liquid in the inner bath of <see cref="BathLineControl"/>.
    /// </summary>
    public enum BathLevelSource
    {
        /// <summary>No liquid is drawn.</summary>
        None = 0,

        /// <summary>Liquid is filled up to the highest inner capacitive sensor that is on.</summary>
        Sensor = 1,

        /// <summary>Liquid is filled continuously from the N2 analog level value.</summary>
        Analog = 2
    }
}
