using AutoMapper;
using StarLab.Application.Workspace.Documents;
using StarLab.Shared;

namespace StarLab.Application.Workspace
{
    /// <summary>
    /// A use case that copies a folder at a specified location within the workspace hierarchy.
    /// </summary>
    internal class CutAndPasteUseCase : UseCase<IWorkspaceOutputPort>, IUseCase<ClipboardUseCaseArgs>
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="CutAndPasteUseCase"/> class.
        /// </summary>
        /// <param name="outputPort">Updates the UI in response to the execution of the use case.</param>
        /// <param name="Mapper">Maps model objects to data transfer objects and vice versa.</param>
        public CutAndPasteUseCase(IWorkspaceOutputPort OutputPort, IMapper Mapper)
            : base(OutputPort, Mapper) { }

        /// <summary>
        /// Executes the use case.
        /// </summary>
        /// <param name="args">The <see cref="ClipboardUseCaseArgs"/> that provide all of the information required to execute the use case.</param>
        /// <exception cref="InvalidOperationException"></exception>
        public void Execute(ClipboardUseCaseArgs args)
        {
            var workspace = new Workspace(args.Workspace);

            if (workspace.IsFolder(args.Destination) || workspace.IsProject(args.Destination))
            {
                CutAndPaste(workspace, args.Source, workspace.GetFolder(args.Destination), args.Replace);
            }
            else
            {
                throw new Exception(ExceptionMessages.InvalidDestination(args.Destination));
            }

            OutputPort.UpdateWorkspace(Mapper.Map<WorkspaceDTO>(workspace));

            OutputPort.ClearClipboard();
        }

        /// <summary>
        /// Moves the specified source folder or document to the specified destination folder within the workspace hierarchy.
        /// </summary>
        /// <param name="workspace">The current <see cref="Workspace"/>.</param>
        /// <param name="source">The key that identifies the document or folder being moved.</param>
        /// <param name="destination">The destination <see cref="IFolder"/>.</param>
        /// <param name="replace">true to replace the folder in the destination folder with the folder being moved; <c>false</c>.</param>
        /// <exception cref="InvalidOperationException"></exception>
        private void CutAndPaste(Workspace workspace, string source, IFolder destination, bool replace)
        {
            if (workspace.IsFolder(source) || workspace.IsProject(source))
            {
                var folder = workspace.GetFolder(source);

                if (destination.Path == folder.Path || (FolderNameExists(destination, folder.Name) && !replace))
                {
                    throw new FolderExistsException(folder.Path, destination.Path);
                }

                MoveFolder(workspace, folder, destination, replace);
            }
            else
            {
                var id = new DocumentID(source);

                if (workspace.IsDocument(id))
                {
                    var document = workspace.GetDocument(id);

                    if (DocumentNameExists(destination, document.Name) && replace)
                    {
                        workspace.DeleteDocument(GetDocumentID(destination, document.Name));
                    }

                    MoveDocument(workspace, document, destination);
                }
                else
                {
                    throw new Exception(ExceptionMessages.InvalidSource(source));
                }
            }
        }

        /// <summary>
        /// Moves the <see cref="Document"/> provided from its current location in the workspace hierarchy to the specified <see cref="IFolder"/>.
        /// </summary>
        /// <param name="workspace">The current <see cref="Workspace"/>.</param>
        /// <param name="document">The <see cref="Document"/> that is being moved.</param>
        /// <param name="destination">The destination <see cref="IFolder"/>.</param>
        /// <param name="replace">true to replace the document in the destination folder with the document being moved; <c>false</c>.</param>
        private void MoveDocument(Workspace workspace, Document document, IFolder destination, bool replace)
        {
            workspace.DeleteDocument(document);

            if (DocumentNameExists(destination, document.Name) && replace)
            {
                workspace.DeleteDocument(GetDocumentID(destination, document.Name));
            }

            document.SetFolder(destination);
            workspace.AddDocument(document);
        }

        /// <summary>
        /// Moves the <see cref="Document"/> provided from its current location in the workspace hierarchy to the specified <see cref="IFolder"/>.
        /// </summary>
        /// <param name="workspace">The current <see cref="Workspace"/>.</param>
        /// <param name="document">The <see cref="Document"/> that is being moved.</param>
        /// <param name="destination">The destination <see cref="IFolder"/>.</param>
        private void MoveDocument(Workspace workspace, Document document, IFolder destination)
        {
            if (document.Path == destination.Path || DocumentNameExists(destination, document.Name))
            {
                throw new DocumentExistsException(document.ID, document.Name, destination.Path);
            }

            workspace.DeleteDocument(document);
            document.SetFolder(destination);
            workspace.AddDocument(document);
        }

        /// <summary>
        /// Moves the <see cref="IFolder"/> provided from its current location in the workspace hierarchy to the specified destination folder.
        /// </summary>
        /// <param name="workspace">The current <see cref="Workspace"/>.</param>
        /// <param name="folder">The <see cref="IFolder"/> that is being moved.</param>
        /// <param name="destination">The <see cref="IFolder"/> that is the destination for the cut folder.</param>
        /// <param name="replace">true to replace the contents of existing folders with the contents of the cut folder in the event of name collisions; <c>false</c>.</param>
        private void MoveFolder(Workspace workspace, IFolder folder, IFolder destination, bool replace)
        {
            var documents = new List<Document>(folder.Documents);
            var target = GetFolder(workspace, destination, folder.Name);

            foreach (var document in documents)
            {
                MoveDocument(workspace, document, target, replace);
            }

            var children = new List<IFolder>(folder.Folders);

            foreach (var child in children)
            {
                MoveFolder(workspace, child, target, replace);
            }

            workspace.DeleteFolder(folder);
        }

        /// <summary>
        /// Determines whether the <see cref="IFolder"> provided contains a document with the specified name.
        /// </summary>
        /// <param name="folder">The <see cref="IFolder"/> being searched.</param>
        /// <param name="name">The name of the document.</param>
        /// <returns><c>true</c> if the folder contains a document with the specified name; <c>false</c> otherwise.</returns>
        private static bool DocumentNameExists(IFolder folder, string name)
        {
            foreach (var document in folder.Documents)
            {
                if (document.Name == name) return true;
            }

            return false;
        }

        /// <summary>
        /// Determines whether the <see cref="IFolder"> provided contains a child folder with the specified name.
        /// </summary>
        /// <param name="folder">The <see cref="IFolder"/> being searched.</param>
        /// <param name="name">The name of the child folder.</param>
        /// <returns><c>true</c> if the folder contains a child folder with the specified name; <c>false</c> otherwise.</returns>
        private static bool FolderNameExists(IFolder folder, string name)
        {
            foreach (var child in folder.Folders)
            {
                if (child.Name == name) return true;
            }

            return false;
        }

        /// <summary>
        /// Gets the ID of the document with the specified name and containing folder.
        /// </summary>
        /// <param name="folder">The <see cref="IFolder"/> that contains the document.</param>
        /// <param name="name">The name of the document.</param>
        /// <returns>The ID of the document with the specified name.</returns>
        private static DocumentID GetDocumentID(IFolder folder, string name)
        {
            foreach (var document in folder.Documents)
            {
                if (document.Name == name) return document.ID;
            }

            throw new Exception(ExceptionMessages.DocumentNotFound(name, folder.Path));
        }

        /// <summary>
        /// Gets the specified <see cref="IFolder"/>. If the folder does not exist it will be created.
        /// </summary>
        /// <param name="parent">The <see cref="IFolder"/> that contains the required folder.</param>
        /// <param name="name">The name of the required folder.</param>
        /// <returns>The specified <see cref="IFolder"/>.</returns>
        private static IFolder GetFolder(Workspace workspace, IFolder parent, string name)
        {
            IFolder folder;

            if (parent.ContainsFolder(name))
            {
                folder = workspace.GetFolder($"{parent.Path}/{name}");
            }
            else
            {
                folder = workspace.AddFolder(name, parent);
            }

            return folder;
        }
    }
}
