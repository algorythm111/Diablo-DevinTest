using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls.WaterfallAnalysis
{
    //
    // Summary:
    //     Notifies one or more waiting threads that an event has occurred. This class cannot
    //     be inherited.
    [ComVisible(true)]
    public sealed class ManualResetEvent //: EventWaitHandle
    {
        //
        // Summary:
        //     Initializes a new instance of the System.Threading.ManualResetEvent class with
        //     a Boolean value indicating whether to set the initial state to signaled.
        //
        // Parameters:
        //   initialState:
        //     true to set the initial state signaled; false to set the initial state to nonsignaled.
        //public ManualResetEvent(bool initialState);
        private bool initialState;

        public ManualResetEvent(bool initialState)
        {
            this.initialState = initialState;
        }
    }
}
