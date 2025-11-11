using OpenTap;
using System;


namespace OpenTap.Plugins.XSA
{
    public partial class XSA : ScpiInstrument
    {
        // ==============================
        #region MARKER
        // ==============================
        public void MarkerAllOff()
        {
            ScpiCommand(":CALC:MARK:AOFF");
        }

        public void SetMarkerMode(int index, MarkerMode mode)
        {
            int m = Math.Max(1, Math.Min(24, index));
            ScpiCommand($":CALC:MARK{m}:MODE {mode}");
        }

        public void SetMarkerX(int index, string xHz)
        {
            int m = Math.Max(1, Math.Min(24, index));
            ScpiCommand($":CALC:MARK{m}:X {xHz}");
        }

        public void SetMarkerY(int index, string yAmpl)
        {
            int m = Math.Max(1, Math.Min(24, index));
            ScpiCommand($":CALC:MARK{m}:Y {yAmpl}");
        }

        public void SetMarkerTable(bool on)
        {
            ScpiCommand($":CALC:MARK:TABL:STAT {(on ? "ON" : "OFF")}");
        }

        public void SetMarkerCouple(bool on)
        {
            ScpiCommand($":CALC:MARK:COUP:STAT {(on ? "ON" : "OFF")}");
        }

        public void MarkerToCenter(int index)
        {
            int m = Math.Max(1, Math.Min(24, index));
            ScpiCommand($":CALC:MARK{m}:SET:CENT");
        }

        public void MarkerToRefLevel(int index)
        {
            int m = Math.Max(1, Math.Min(24, index));
            ScpiCommand($":CALC:MARK{m}:SET:RLEV");
        }
        #endregion
        // ==============================
        #region PEAK (marker-related)
        // ==============================
        public void DoPeakOperation(int index, PeakAction action)
        {
            int m = Math.Max(1, Math.Min(24, index));

            // most peak ops need marker in POSition
            ScpiCommand($":CALC:MARK{m}:MODE POS");

            switch (action)
            {
                case PeakAction.MaxPeak:
                    ScpiCommand($":CALC:MARK{m}:MAX:PEAK");
                    break;
                case PeakAction.NextPeak:
                    ScpiCommand($":CALC:MARK{m}:MAX:NEXT");
                    break;
                case PeakAction.RightPeak:
                    ScpiCommand($":CALC:MARK{m}:MAX:RIGH");
                    break;
                case PeakAction.LeftPeak:
                    ScpiCommand($":CALC:MARK{m}:MAX:LEFT");
                    break;
                case PeakAction.MinPeak:
                    ScpiCommand($":CALC:MARK{m}:MIN:PEAK");
                    break;
                case PeakAction.PeakToPeak:
                    ScpiCommand($":CALC:MARK{m}:PTPE");
                    break;
            }
        }
        #endregion
        // ==============================
        #region TRACE
        // ==============================

        public void SetTraceType(int traceIndex, TraceType type)
        {
            int n = Math.Max(1, Math.Min(6, traceIndex));
            // Use placeholders so [Scpi] attribute formats the enum token
            ScpiCommand(":TRACe{0}:TYPE {1}", n, type);
            ScpiQuery("*OPC?");
        }

        public void SetTraceUpdate(int traceIndex, TriState state)
        {
            if (state == TriState.NoChange) return;

            int n = Math.Max(1, Math.Min(6, traceIndex));
            ScpiCommand(":TRACe{0}:UPDate:STATe {1}", n, (state == TriState.On ? 1 : 0));
            ScpiQuery("*OPC?");
        }

        public void SetTraceDisplay(int traceIndex, TriState state)
        {
            if (state == TriState.NoChange) return;

            int n = Math.Max(1, Math.Min(6, traceIndex));
            ScpiCommand(":TRACe{0}:DISPlay:STATe {1}", n, (state == TriState.On ? 1 : 0));
            ScpiQuery("*OPC?");
        }
    }
}
#endregion