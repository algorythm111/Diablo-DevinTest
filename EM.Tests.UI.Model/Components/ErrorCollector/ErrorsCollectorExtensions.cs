namespace EM.Tests.UI.Model.Components.ErrorCollector
{
    /// <summary>
    /// Extensions for ErrorCollector structure
    /// </summary>
    public static class ErrorsCollectorExtensions
    {
        /// <summary>
        /// Add recrd to colection
        /// </summary>
        /// <param name="first">Collection</param>
        /// <param name="second">Additional</param>
        /// <returns></returns>
        public static ErrorsCollector Add(this ErrorsCollector first, ErrorsCollector second)
        {
            first.Count = first.Count + second.Count;
            first.ErrorMessage = first.ErrorMessage + 
                (first.ErrorMessage == "" || second.ErrorMessage == "" ? "" : System.Environment.NewLine) 
                + second.ErrorMessage;
            first.ListOfFields.AddRange(second.ListOfFields);
            return first;
        }

        /// <summary>
        /// Collect one error record
        /// </summary>
        /// <param name="collector">Collection</param>
        /// <param name="message">Message</param>
        /// <param name="field">Problematic field</param>
        /// <returns></returns>
        public static ErrorsCollector CollectOne(this ErrorsCollector collector, string message, string field)
        {
            collector.Count = collector.Count + 1;
            collector.ErrorMessage = collector.ErrorMessage +
                (collector.ErrorMessage == "" || message == "" ? "" : System.Environment.NewLine)
                + message;
            collector.ListOfFields.AddRange(collector.ListOfFields);
            collector.ListOfFields.Add(field);
            return collector;
        }
    }
}
