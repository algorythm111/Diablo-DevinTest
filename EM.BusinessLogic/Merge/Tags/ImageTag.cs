namespace EM.BusinessLogic.Merge.Tags
{
    public abstract class ImageTag : MergeTag
    {
        internal ImageTagValue OverrideValue { get; set; }

        public ImageTag(MergeContext mergeContext, params string[] keys)
            : base(mergeContext, keys)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        /// <exception cref="MissingContextException"></exception>
        /// <exception cref="MissingEntityException"></exception>
        public ImageTagValue Resolve(params string[] parameters)
        {
            if (OverrideValue != null)
            {
                return OverrideValue;
            }

            return GetValue(parameters);
        }

        /// <summary>
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        /// <exception cref="MissingContextException"></exception>
        /// <exception cref="MissingEntityException"></exception>
        protected abstract ImageTagValue GetValue(params string[] parameters);

    }
}
