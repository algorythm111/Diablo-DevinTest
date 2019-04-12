namespace EM.BusinessLogic.Interfaces
{
    /// <summary>
    /// Define how to locate files in either a web hosted or local environment
    /// </summary>
    public interface IPathProvider
    {
        /// <summary>
        /// Get the local physical path for the specified path
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        string MapPath(string path);
    }
}
