namespace StarLab.Presentation.Workspace.Documents
{
    /// <summary>
    /// Provides data for the <see cref="AddDocumentViewPresenter.Run(IRunArguments)"/> method.
    /// </summary>
    public struct AddDocumentArguments : IRunArguments
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="AddDocumentArguments"/> struct.
        /// </summary>
        /// <param name="path">The path to the document within the workspace hierarchy.</param>
        /// <param name="type">The document type.</param>
        public AddDocumentArguments(string path, DocumentTypes type)
        {
            DocumentType = type;
            Path = path;
        }

        /// <summary>
        /// Gets the document type.
        /// </summary>
        public DocumentTypes DocumentType { get; }

        /// <summary>
        /// Gets the path to the document within the workspace hierarchy.
        /// </summary>
        public string Path { get; }
    }
}
