using System;
using OpenTap;

namespace OpenTap.Plugins.XSA.Instrument



{
    [Display("XSA",
        Description: "SCPI instrument for Keysight N90xx / X-Series spectrum analyzers",
        Group: "Instruments")]

    public partial class XSA : ScpiInstrument
    {
        public string[] Options { get; private set; }

        public XSA()
        {
            Name = "My Spectrum Analyzer";
        }

        public override void Open()
        {
            base.Open();

            // your check from earlier
            if (!IdnString.Contains("N90"))
            {
                Log.Error("This instrument driver does not support the connected instrument.");
                throw new ArgumentException("Wrong instrument type.");
            }

            // read options
            Options = ScpiQuery("*OPT?").Replace("\"", "").Split(',');
        }

        public override void Close()
        {
            // any shutdown if needed
            base.Close();
        }
    }
}
