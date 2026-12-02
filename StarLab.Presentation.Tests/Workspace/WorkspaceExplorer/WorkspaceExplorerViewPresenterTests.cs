#pragma warning disable CS8604 // Possible null reference argument.
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.

using StarLab.Application;
using StarLab.Application.Workspace;
using StarLab.Presentation.Workspace.Documents;
using Stratosoft.Commands;
using System.Drawing;

namespace StarLab.Presentation.Workspace.WorkspaceExplorer
{
    // TODO: CopyAndPaste to a subtree to check that infinite recursion is prevented

    /// <summary>
    /// A class for performing unit tests on the <see cref="WorkspaceExplorerViewPresenter"/> class.
    /// </summary>
    public class WorkspaceExplorerViewPresenterTests : PresenterTests
    {
        private IWorkspaceExplorerView view; // A mock of the IWorkspaceExplorerView interface that can be used in the unit tests.

        private IWorkspace workspace; // A mock of the IWorkspace interface that can be used in the unit tests.

        /// <summary>
        /// Registers the dependencies with the IoC container and initialises the class level variables before each test.
        /// </summary>
        public override void SetUp()
        {
            base.SetUp();

            var filename = GetPath("Workspace-1.slw");

            var dto = container.Resolve<ISerialisationService>().DeserialiseWorkspace(filename);

            dto.FileName = filename;

            workspace = new Workspace(dto);

            view = Substitute.For<IWorkspaceExplorerView>();
            view.ID.Returns(ViewIDs.WorkspaceExplorer);
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter(IWorkspaceExplorerView, ISessionContext, ICommandManager, IServiceRegistry, IEventAggregator)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstruction()
        {
            var presenter = new WorkspaceExplorerViewPresenter(view, container.Resolve<ISessionContext>(), container.Resolve<ICommandManager>(), container.Resolve<IServiceRegistry>(), events);

            Assert.That(presenter, Is.Not.Null);

            view.Received().Attach(Arg.Is(presenter));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter(IWorkspaceExplorerView, ISessionContext, ICommandManager, IServiceRegistry, IEventAggregator)"/> constructor throws an exception when the commands argument is null.
        /// </summary>
        [Test]
        public void TestConstructionThrowsExceptionWhenCommandsIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new WorkspaceExplorerViewPresenter(view, container.Resolve<ISessionContext>(), null, container.Resolve<IServiceRegistry>(), events));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter(IWorkspaceExplorerView, ISessionContext, ICommandManager, IServiceRegistry, IEventAggregator)"/> constructor throws an exception when the context argument is null.
        /// </summary>
        [Test]
        public void TestConstructionThrowsExceptionWhenContextIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new WorkspaceExplorerViewPresenter(view, null, container.Resolve<ICommandManager>(), container.Resolve<IServiceRegistry>(), events));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter(IWorkspaceExplorerView, ISessionContext, ICommandManager, IServiceRegistry, IEventAggregator)"/> constructor throws an exception when the events argument is null.
        /// </summary>
        [Test]
        public void TestConstructionThrowsExceptionWhenEventsIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new WorkspaceExplorerViewPresenter(view, container.Resolve<ISessionContext>(), container.Resolve<ICommandManager>(), container.Resolve<IServiceRegistry>(), null));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter(IWorkspaceExplorerView, ISessionContext, ICommandManager, IServiceRegistry, IEventAggregator)"/> constructor throws an exception when the services argument is null.
        /// </summary>
        [Test]
        public void TestConstructionThrowsExceptionWhenServicesIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new WorkspaceExplorerViewPresenter(view, container.Resolve<ISessionContext>(), container.Resolve<ICommandManager>(), null, events));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter(IWorkspaceExplorerView, ISessionContext, ICommandManager, IServiceRegistry, IEventAggregator)"/> constructor throws an exception when the view argument is null.
        /// </summary>
        [Test]
        public void TestConstructionThrowsExceptionWhenViewIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new WorkspaceExplorerViewPresenter(null, container.Resolve<ISessionContext>(), container.Resolve<ICommandManager>(), container.Resolve<IServiceRegistry>(), events));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.AddProject()"/> method works correctly.
        /// </summary>
        [Test]
        [Ignore("Not implemented")]
        public void TestAddProject()
        {
            //var presenter = CreatePresenter(view, workspace);

            //presenter.AddProject();
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Collapse(string)"/> method works correctly for a folder.
        /// </summary>
        [Test]
        public void TestCollapseFolder()
        {
            var key = "Workspace/Henry Draper Catalog/Tables";

            var presenter = CreatePresenter(view, workspace);

            presenter.Collapse(key);

            view.Received(1).ExpandNode(Constants.Workspace);

            view.Received(1).CollapseNode(key);
            view.Received(1).CollapseNode($"{key}/Brightest");
            view.Received(1).CollapseNode($"{key}/Closest");
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Collapse(string)"/> method works correctly for a project.
        /// </summary>
        [Test]
        public void TestCollapseProject()
        {
            var key = "Workspace/Henry Draper Catalog";

            var presenter = CreatePresenter(view, workspace);

            presenter.Collapse(key);

            view.Received(1).ExpandNode(Constants.Workspace);

            view.Received(1).CollapseNode(key);
            view.Received(1).CollapseNode($"{key}/Charts");
            view.Received(1).CollapseNode($"{key}/Charts/HRDiagrams1");
            view.Received(1).CollapseNode($"{key}/Charts/HRDiagrams2");
            view.Received(1).CollapseNode($"{key}/Charts/HRDiagrams3");
            view.Received(1).CollapseNode($"{key}/Charts/Spectra");
            view.Received(1).CollapseNode($"{key}/Tables");
            view.Received(1).CollapseNode($"{key}/Tables/Brightest");
            view.Received(1).CollapseNode($"{key}/Tables/Closest");
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Collapse(string)"/> method works correctly for the workspace.
        /// </summary>
        [Test]
        public void TestCollapseWorkspace()
        {
            var key1 = "Workspace/Henry Draper Catalog";
            var key2 = "Workspace/Yale Bright Star Catalog";

            var presenter = CreatePresenter(view, workspace);

            presenter.Collapse("Workspace");

            view.Received(1).ExpandNode(Constants.Workspace);

            view.Received(1).CollapseNode(key1);
            view.Received(1).CollapseNode($"{key1}/Charts");
            view.Received(1).CollapseNode($"{key1}/Charts/HRDiagrams1");
            view.Received(1).CollapseNode($"{key1}/Charts/HRDiagrams2");
            view.Received(1).CollapseNode($"{key1}/Charts/HRDiagrams3");
            view.Received(1).CollapseNode($"{key1}/Charts/Spectra");
            view.Received(1).CollapseNode($"{key1}/Tables");
            view.Received(1).CollapseNode($"{key1}/Tables/Brightest");
            view.Received(1).CollapseNode($"{key1}/Tables/Closest");

            view.Received(1).CollapseNode(key2);
            view.Received(1).CollapseNode($"{key2}/Charts");
            view.Received(1).CollapseNode($"{key2}/Charts/HRDiagrams");
            view.Received(1).CollapseNode($"{key2}/Charts/Spectra");
            view.Received(1).CollapseNode($"{key2}/Tables");
            view.Received(1).CollapseNode($"{key2}/Tables/Brightest");
            view.Received(1).CollapseNode($"{key2}/Tables/Closest");
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Copy(string)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestCopy()
        {
            var key = "Workspace/Henry Draper Catalog/Charts/HRDiagrams";

            var presenter = CreatePresenter(view, workspace);

            presenter.Copy(key);

            view.Clipboard.Received(1).SetText(key);
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Copy(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly for a document.
        /// </summary>
        [Test]
        public void TestCopyAndPasteDocument()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            presenter.Copy(id);

            view.Clipboard.GetText().Returns(id);

            presenter.Paste("Workspace/Henry Draper Catalog/Charts/HRDiagrams2");

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams2" && document.ID != id && document.Name == "HR-Diagram 1") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.ID == id && document.Name == "HR-Diagram 1")));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Copy(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly when a document with the same name already exists in the destination folder.
        /// </summary>
        [Test]
        public void TestCopyAndPasteDocumentWhenDocumentAlreadyExists()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            presenter.Copy(id);

            view.Clipboard.GetText().Returns(id);

            presenter.Paste("Workspace/Henry Draper Catalog/Charts/HRDiagrams3");

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams3" && document.ID != id && document.Name == "HR-Diagram 1 - Copy") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.ID == id && document.Name == "HR-Diagram 1")));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Copy(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly when a document with the same name already exists in the destination folder.
        /// </summary>
        [Test]
        public void TestCopyAndPasteDocumentWhenSourceAndDestinationAreTheSame()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            WorkspaceDTO? dto = null;

            port.UpdateWorkspace(Arg.Do<WorkspaceDTO>(arg => dto = arg));

            var presenter = CreatePresenter(view, workspace, port);

            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            presenter.Copy(id);

            view.Clipboard.GetText().Returns(id);

            presenter.Paste("Workspace/Henry Draper Catalog/Charts/HRDiagrams1");

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.ID != id && document.Name == "HR-Diagram 1 - Copy") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.ID == id && document.Name == "HR-Diagram 1")));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Copy(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly for a folder.
        /// </summary>
        [Test]
        public void TestCopyAndPasteFolder()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Charts/HRDiagrams1";

            presenter.Copy(path);

            view.Clipboard.GetText().Returns(path);

            presenter.Paste("Workspace/Henry Draper Catalog/Charts/HRDiagrams2");

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Folders.Exists(folder => folder.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams2/HRDiagrams1") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams2/HRDiagrams1" && document.Name == "HR-Diagram 1") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams2/HRDiagrams1" && document.Name == "HR-Diagram 2") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams2/HRDiagrams1" && document.Name == "HR-Diagram 3") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 1") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 2") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 3")));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Copy(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly for a folder.
        /// </summary>
        [Test]
        public void TestCopyAndPasteFolderWhenDestinationFolderExists()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            WorkspaceDTO? dto = null;

            port.UpdateWorkspace(Arg.Do<WorkspaceDTO>(arg => dto = arg));

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Charts/HRDiagrams1";

            presenter.Copy(path);

            view.Clipboard.GetText().Returns(path);

            presenter.Paste("Workspace/Henry Draper Catalog/Charts2");

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Folders.Exists(folder => folder.Path == "Workspace/Henry Draper Catalog/Charts2/HRDiagrams1 - Copy") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts2/HRDiagrams1 - Copy" && document.Name == "HR-Diagram 1") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts2/HRDiagrams1 - Copy" && document.Name == "HR-Diagram 2") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts2/HRDiagrams1 - Copy" && document.Name == "HR-Diagram 3") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 1") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 2") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 3")));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Copy(string)"/> method throws an exception when the target is an empty string.
        /// </summary>
        [Test]
        public void TestCopyThrowsExceptionWhenFolderNameIsEmptyString()
        {
            var presenter = CreatePresenter(view, workspace);

            Assert.Throws<ArgumentException>(() => presenter.Copy(string.Empty));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.CreateDatabaseContextMenu(string, IMenuManager)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestCreateDatabaseContextMenu()
        {
            var menu = Substitute.For<IMenuManager>();

            var presenter = CreatePresenter(view, workspace);

            presenter.CreateDatabaseContextMenu("Workspace/Henry Draper Catalog/local", menu);

            //menu.Received(1).AddMenuSeparator();
            //menu.Received(1).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<ICommand>());
            //menu.Received(4).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<Image>(), Arg.Any<ICommand>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.CreateDocumentContextMenu(string, IMenuManager)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestCreateDocumentContextMenu()
        {
            var menu = Substitute.For<IMenuManager>();

            var presenter = CreatePresenter(view, workspace);

            presenter.CreateDocumentContextMenu("Workspace/Henry Draper Catalog/Charts/HRDiagrams/HRDiagrams/HR-Diagram 1", menu);

            menu.Received(1).AddMenuSeparator();
            menu.Received(1).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<ICommand>());
            menu.Received(4).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<Image>(), Arg.Any<ICommand>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.CreateFolderContextMenu(string, IMenuManager)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestCreateFolderContextMenu()
        {
            var menu = Substitute.For<IMenuManager>();

            var presenter = CreatePresenter(view, workspace);

            presenter.CreateFolderContextMenu("Workspace/Henry Draper Catalog/Charts", menu);

            menu.Received(2).AddMenuSeparator();
            menu.Received(1).AddMenuItem(Arg.Any<string>(), Arg.Any<string>());
            menu.Received(1).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<ICommand>());
            menu.Received(5).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<Image>(), Arg.Any<ICommand>());
            menu.Received(3).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<Image>(), Arg.Any<ICommand>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.CreateProjectContextMenu(string, IMenuManager)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestCreateProjectContextMenu()
        {
            var menu = Substitute.For<IMenuManager>();

            var presenter = CreatePresenter(view, workspace);

            presenter.CreateProjectContextMenu("Workspace/Henry Draper Catalog", menu);

            menu.Received(2).AddMenuSeparator();
            menu.Received(1).AddMenuItem(Arg.Any<string>(), Arg.Any<string>());
            menu.Received(1).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<Image>());
            menu.Received(1).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<ICommand>());
            menu.Received(3).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<Image>(), Arg.Any<ICommand>());
            menu.Received(0).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<ICommand>());
            menu.Received(3).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<Image>(), Arg.Any<ICommand>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.CreateWorkspaceContextMenu(string, IMenuManager)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestCreateWorkspaceContextMenu()
        {
            var menu = Substitute.For<IMenuManager>();

            var presenter = CreatePresenter(view, workspace);

            presenter.CreateWorkspaceContextMenu(menu);

            menu.Received(2).AddMenuSeparator();
            menu.Received(1).AddMenuItem(Arg.Any<string>(), Arg.Any<string>());
            menu.Received(2).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<Image>(), Arg.Any<ICommand>());
            menu.Received(1).AddMenuItem(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<ICommand>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Cut(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly for a document.
        /// </summary>
        [Test]
        public void TestCutAndPasteDocument()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            presenter.Cut(id);

            view.Clipboard.GetText().Returns(id);

            presenter.Paste("Workspace/Henry Draper Catalog/Charts/HRDiagrams2");

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams2" && document.ID == id && document.Name == "HR-Diagram 1") &&
                                                                         !dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.ID == id && document.Name == "HR-Diagram 1")));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Cut(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly when a document with the same name already exists in the destination folder and the Cancel option is selected.
        /// </summary>
        [Test]
        public void TestCutAndPasteDocumentWhenDocumentAlreadyExistsWithCancelOptionSelected()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            view.Clipboard.GetText().Returns(id);

            presenter.Cut(id);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Error, InteractionResponses.YesNoCancel).Returns(InteractionResult.Cancel);

            port.ClearReceivedCalls();

            presenter.Paste("Workspace/Henry Draper Catalog/Charts/HRDiagrams3");

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());

            view.Clipboard.Received(1).Clear();
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Cut(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly when a document with the same name already exists in the destination folder and the No option is selected.
        /// </summary>
        [Test]
        public void TestCutAndPasteDocumentWhenDocumentAlreadyExistsWithNoOptionSelected()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            view.Clipboard.GetText().Returns(id);

            presenter.Cut(id);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Error, InteractionResponses.YesNoCancel).Returns(InteractionResult.No);

            port.ClearReceivedCalls();

            presenter.Paste("Workspace/Henry Draper Catalog/Charts/HRDiagrams3");

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());

            view.Clipboard.DidNotReceive().Clear();
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Cut(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly when a document with the same name already exists in the destination folder and the Yes option is selected.
        /// </summary>
        [Test]
        public void TestCutAndPasteDocumentWhenDocumentAlreadyExistsWithYesOptionSelected()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            view.Clipboard.GetText().Returns(id);

            presenter.Cut(id);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Error, InteractionResponses.YesNoCancel).Returns(InteractionResult.Yes);

            presenter.Paste("Workspace/Henry Draper Catalog/Charts/HRDiagrams3");

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams3" && document.ID == id && document.Name == "HR-Diagram 1") &&
                                                                         !dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.ID == id && document.Name == "HR-Diagram 1")));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Cut(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods do nothing when the source and destination are the same.
        /// </summary>
        [Test]
        public void TestCutAndPasteDocumentWhenSourceAndDestinationAreTheSame()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            presenter.Cut(id);

            view.Clipboard.GetText().Returns(id);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OK).Returns(InteractionResult.OK);

            presenter.Paste("Workspace/Henry Draper Catalog/Charts/HRDiagrams/HRDiagrams");

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Cut(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly for a folder.
        /// </summary>
        [Test]
        public void TestCutAndPasteFolder()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Charts/HRDiagrams1";

            presenter.Cut(path);

            view.Clipboard.GetText().Returns(path);

            presenter.Paste("Workspace/Henry Draper Catalog/Charts/HRDiagrams2");

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Folders.Exists(folder => folder.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams2/HRDiagrams1") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams2/HRDiagrams1" && document.Name == "HR-Diagram 1") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams2/HRDiagrams1" && document.Name == "HR-Diagram 2") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams2/HRDiagrams1" && document.Name == "HR-Diagram 3") &&
                                                                         !dto.Projects[0].Folders.Exists(folder => folder.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1") &&
                                                                         !dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 1") &&
                                                                         !dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 2") &&
                                                                         !dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 3")));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Cut(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly when a folder with the same name already exists in the destination folder and the Cancel option is selected.
        /// </summary>
        [Test]
        public void TestCutAndPasteFolderWhenFolderAlreadyExistsWithCancelOptionSelected()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Charts/HRDiagrams1";

            view.Clipboard.GetText().Returns(path);

            presenter.Cut(path);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Error, InteractionResponses.YesNoCancel).Returns(InteractionResult.Cancel);

            port.ClearReceivedCalls();

            presenter.Paste("Workspace/Henry Draper Catalog/Charts2");

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());

            view.Clipboard.Received(1).Clear();
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Cut(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly when a folder with the same name already exists in the destination folder and the No option is selected.
        /// </summary>
        [Test]
        public void TestCutAndPasteFolderWhenFolderAlreadyExistsWithNoOptionSelected()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Charts/HRDiagrams1";

            view.Clipboard.GetText().Returns(path);

            presenter.Cut(path);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Error, InteractionResponses.YesNoCancel).Returns(InteractionResult.No);

            port.ClearReceivedCalls();

            presenter.Paste("Workspace/Henry Draper Catalog/Charts2");

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());

            view.Clipboard.DidNotReceive().Clear();
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Cut(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods work correctly when a folder with the same name already exists in the destination folder and the Yes option is selected.
        /// </summary>
        [Test]
        public void TestCutAndPasteFolderWhenFolderAlreadyExistsWithYesOptionSelected()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Charts/HRDiagrams1";

            view.Clipboard.GetText().Returns(path);

            presenter.Cut(path);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Error, InteractionResponses.YesNoCancel).Returns(InteractionResult.Yes);

            presenter.Paste("Workspace/Henry Draper Catalog/Charts2");

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Folders.Exists(folder => folder.Path == "Workspace/Henry Draper Catalog/Charts2/HRDiagrams1") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts2/HRDiagrams1" && document.Name == "HR-Diagram 1") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts2/HRDiagrams1" && document.ID == "E24FA5BD-FB27-41C9-AED1-25B837A6C152" && document.Name == "HR-Diagram 2") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts2/HRDiagrams1" && document.Name == "HR-Diagram 3") &&
                                                                         dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts2/HRDiagrams1" && document.Name == "HR-Diagram 4") &&
                                                                         !dto.Projects[0].Folders.Exists(folder => folder.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1") &&
                                                                         !dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 1") &&
                                                                         !dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 2") &&
                                                                         !dto.Projects[0].Documents.Exists(document => document.Path == "Workspace/Henry Draper Catalog/Charts/HRDiagrams1" && document.Name == "HR-Diagram 3")));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Cut(string)"/> and <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> methods do nothing when the source and destination are the same.
        /// </summary>
        [Test]
        public void TestCutAndPasteFolderWhenSourceAndDestinationAreTheSame()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Charts/HRDiagrams/HRDiagrams";

            presenter.Cut(path);

            view.Clipboard.GetText().Returns(path);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OK).Returns(InteractionResult.OK);

            presenter.Paste("Workspace/Henry Draper Catalog/Charts/HRDiagrams");

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Cut(string)"/> method throws an exception when the target is an empty string.
        /// </summary>
        [Test]
        public void TestCutThrowsExceptionWhenFolderNameIsEmptyString()
        {
            var presenter = CreatePresenter(view, workspace);

            Assert.Throws<ArgumentException>(() => presenter.Cut(string.Empty));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteDocument(string)"/> method deletes the specified document when confirmation of the deletion is not provided.
        /// </summary>
        [Test]
        public void TestDeleteDocumentThatDoesNotExist()
        {
            var id = "EBD0CED6-A2D0-4A77-A65D-69EB1A0585A8";

            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            presenter.DeleteDocument(id);

            controller.DidNotReceive().ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OKCancel);

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteDocument(string)"/> method deletes the specified document when confirmation of the deletion is provided.
        /// </summary>
        [Test]
        public void TestDeleteDocumentWithConfirmation()
        {
            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OKCancel).Returns(InteractionResult.OK);

            presenter.DeleteDocument(id);

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Documents.Count == 5 && !dto.Projects[0].Documents.Exists(document => document.ID == id)));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteDocument(string)"/> method does nothing when confirmation of the deletion is not provided.
        /// </summary>
        [Test]
        public void TestDeleteDocumentWithoutConfirmation()
        {
            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OKCancel).Returns(InteractionResult.Cancel);

            presenter.DeleteDocument(id);

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteFolder(string)"/> method deletes the specified empty folder without requiring confirmation.
        /// </summary>
        [Test]
        public void TestDeleteEmptyFolder()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Charts/Spectra";

            presenter.DeleteFolder(path);

            controller.DidNotReceive().ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OKCancel);

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Folders.Count == 9 && !dto.Projects[0].Folders.Exists(folder => folder.Path == path)));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteFolder(string)"/> method does nothing when the specified folder does not exist.
        /// </summary>
        [Test]
        public void TestDeleteFolderThatDoesNotExist()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Spectra";

            presenter.DeleteFolder(path);

            controller.DidNotReceive().ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OKCancel);

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteFolder(string)"/> method deletes the specified folder when confirmation of the deletion is provided.
        /// </summary>
        [Test]
        public void TestDeleteFolderWithConfirmation()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Charts";

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OKCancel).Returns(InteractionResult.OK);

            presenter.DeleteFolder(path);

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Folders.Count == 5 && !dto.Projects[0].Folders.Exists(folder => folder.Path == path)));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteFolder(string)"/> method does nothing when confirmation of the deletion is not provided.
        /// </summary>
        [Test]
        public void TestDeleteFolderWithoutConfirmation()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Charts";

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OKCancel).Returns(InteractionResult.Cancel);

            presenter.DeleteFolder(path);

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteFolder(string)"/> method throws an exception when the folder name is an empty string.
        /// </summary>
        [Test]
        public void TestDeleteFolderThrowsExceptionWhenFolderNameIsEmptyString()
        {
            var presenter = CreatePresenter(view, workspace);

            Assert.Throws<ArgumentException>(() => presenter.DeleteFolder(string.Empty));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteProject(string)"/> method does nothing when the specified project does not exist.
        /// </summary>
        [Test]
        public void TestDeleteProjectThatDoesNotExist()
        {
            var project = "Workspace/Hipparcos Catalog";

            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            presenter.DeleteProject(project);

            controller.DidNotReceive().ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OKCancel);

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteProject(string)"/> method deletes the specified project when confirmation of the deletion is provided.
        /// </summary>
        [Test]
        public void TestDeleteProjectWithConfirmation()
        {
            var project = "Workspace/Henry Draper Catalog";

            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OKCancel).Returns(InteractionResult.OK);

            presenter.DeleteProject(project);

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects.Count == 1 && !dto.Projects.Exists(project => project.Name == "Henry Draper Catalog")));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteProject(string)"/> method does nothing when confirmation of the deletion is provided.
        /// </summary>
        [Test]
        public void TestDeleteProjectWithoutConfirmation()
        {
            var project = "Workspace/Henry Draper Catalog";

            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            controller.ShowMessage(Arg.Any<string>(), InteractionType.Warning, InteractionResponses.OKCancel).Returns(InteractionResult.Cancel);

            presenter.DeleteProject(project);

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.DeleteProject(string)"/> method throws an exception when the project name is an empty string.
        /// </summary>
        [Test]
        public void TestDeleteProjectThrowsExceptionWhenProjectNameIsEmptyString()
        {
            var presenter = CreatePresenter(view, workspace);

            Assert.Throws<ArgumentException>(() => presenter.DeleteProject(string.Empty));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.FolderCollapsed(string)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestFolderCollapsed()
        {
            var folder = Substitute.For<IFolder>();

            var workspace = Substitute.For<IWorkspace>();

            var path = "Workspace/Henry Draper Catalog/Charts";

            workspace.GetFolder(path).Returns(folder);

            var presenter = CreatePresenter(view, workspace);

            presenter.FolderCollapsed(path);

            folder.Received(1).Collapse();
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.FolderExpanded(string)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestFolderExpanded()
        {
            var folder = Substitute.For<IFolder>();

            var workspace = Substitute.For<IWorkspace>();

            var path = "Workspace/Henry Draper Catalog/Charts";

            workspace.GetFolder(path).Returns(folder);

            var presenter = CreatePresenter(view, workspace);

            presenter.FolderExpanded(path);

            folder.Received(1).Expand();
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.ID"/> property returns the correct value.
        /// </summary>
        [Test]
        public void TestGetID()
        {
            var presenter = CreatePresenter(view, workspace);

            Assert.That(presenter.ID.ToString(), Is.EqualTo("WorkspaceExplorer"));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Initialise(IApplicationController)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestInitialise()
        {
            var presenter = new WorkspaceExplorerViewPresenter(view, container.Resolve<ISessionContext>(), container.Resolve<ICommandManager>(), container.Resolve<IServiceRegistry>(), events);

            presenter.Initialise(controller);

            events.Received(1).Subsribe(presenter);
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Initialise(IApplicationController)"/> method throws an exception when already initialised.
        /// </summary>
        [Test]
        public void TestInitialiseThrowsAnExceptionWhenAlreadyInitialised()
        {
            var presenter = CreatePresenter(view, workspace);

            Assert.Throws<InvalidOperationException>(() => presenter.Initialise(controller));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.OnEvent(ActiveDocumentChangedEventArgs)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestOnActiveDocumentChangedEvent()
        {
            var commands = Substitute.For<ICommandManager>();

            var presenter = CreatePresenter(view, workspace, commands);

            commands.ClearReceivedCalls();

            presenter.OnEvent(new ActiveDocumentChangedEventArgs(workspace));

            commands.Received(1).GetCommand("WorkspaceExplorer.Synchronise");
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.OnEvent(WorkspaceChangedEventArgs)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestOnWorkspaceChangedEvent()
        {
            var commands = Substitute.For<ICommandManager>();

            var presenter = CreatePresenter(view, workspace, commands);

            commands.ClearReceivedCalls();
            
            view.ClearReceivedCalls();

            presenter.OnEvent(new WorkspaceChangedEventArgs(workspace));

            view.Received(1).Clear();

            view.Received(1).AddWorkspaceNode("Workspace", "Workspace 'Workspace-1'", 0);

            view.Received().AddDocumentNode(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<int>());
            view.Received().AddProjectNode(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<int>());
            view.Received().AddFolderNode(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<int>());

            commands.Received(1).GetCommand("WorkspaceExplorer.CollapseWorkspace");
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.OpenDocument(string)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestOpenDocument()
        {
            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            var presenter = CreatePresenter(view, workspace);

            presenter.OpenDocument(id);

            controller.Received(1).ShowDocument(Arg.Is<IDocument>(document => document.ID.ToString() == id));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Paste(string)"/> method throws an exception when the target is an empty string.
        /// </summary>
        [Test]
        public void TestPasteThrowsExceptionWhenFolderNameIsEmptyString()
        {
            var presenter = CreatePresenter(view, workspace);

            Assert.Throws<ArgumentException>(() => presenter.Paste(string.Empty));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.ProjectCollapsed(string)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestProjectCollapsed()
        {
            var project = Substitute.For<IProject>();

            var workspace = Substitute.For<IWorkspace>();

            var path = "Workspace/Henry Draper Catalog";

            workspace.GetProject(path).Returns(project);

            var presenter = CreatePresenter(view, workspace);

            presenter.ProjectCollapsed(path);

            project.Received(1).Collapse();
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.ProjectExpanded(string)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestProjectExpanded()
        {
            var project = Substitute.For<IProject>();

            var workspace = Substitute.For<IWorkspace>();

            var path = "Workspace/Henry Draper Catalog";

            workspace.GetProject(path).Returns(project);

            var presenter = CreatePresenter(view, workspace);

            presenter.ProjectExpanded(path);

            project.Received(1).Expand();
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.RenameDocument(string, string)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestRenameDocument()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var id = "FB97BA9C-7B51-43F9-9025-ED54A90DB990";

            Assert.True(presenter.RenameDocument(id, "HR-1"));

            port.Received(1).UpdateDocument(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Documents.Exists(document => document.ID == id && document.Name == "HR-1")), id);
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.RenameDocument(string, string)"/> method throws an exception when the key is an empty string.
        /// </summary>
        [Test]
        public void TestRenameDocumentThrowsExceptionWhenKeyIsEmptyString()
        {
            var presenter = CreatePresenter(view, workspace);

            Assert.Throws<ArgumentException>(() => presenter.RenameDocument(string.Empty, "HR-Diagramn (1)"));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.RenameDocument(string, string)"/> method returns false when the name is invalid.
        /// </summary>
        [Test]
        public void TestRenameDocumentWhenNameIsInvalid()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            Assert.False(presenter.RenameDocument("FB97BA9C-7B51-43F9-9025-ED54A90DB990", string.Empty));

            controller.Received(1).ShowMessage(Arg.Any<string>(), InteractionType.Error, InteractionResponses.OK);

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.RenameDocument(string, string)"/> method returns false when a document with the same name already exists.
        /// </summary>
        [Test]
        public void TestRenameDocumentWhenDocumentAlreadyExists()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            Assert.False(presenter.RenameDocument("FB97BA9C-7B51-43F9-9025-ED54A90DB990", "HR-Diagram 2"));

            controller.Received(1).ShowMessage(Arg.Any<string>(), InteractionType.Error, InteractionResponses.OK);

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.RenameFolder(string, string)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestRenameFolder()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var path = "Workspace/Henry Draper Catalog/Charts";

            Assert.True(presenter.RenameFolder(path, "Graphs"));

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.Projects[0].Folders.Exists(folder => folder.Path == "Workspace/Henry Draper Catalog/Graphs")));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.RenameFolder(string, string)"/> method throws an exception when the key is an empty string.
        /// </summary>
        [Test]
        public void TestRenameFolderThrowsExceptionWhenKeyIsEmptyString()
        {
            var presenter = CreatePresenter(view, workspace);

            Assert.Throws<ArgumentException>(() => presenter.RenameFolder(string.Empty, "Plots"));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.RenameFolder(string, string)"/> method returns false when a folder with the same name already exists.
        /// </summary>
        [Test]
        public void TestRenameFolderWhenFolderAlreadyExists()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            Assert.False(presenter.RenameFolder("Workspace/Henry Draper Catalog/Charts", "Tables"));

            controller.Received(1).ShowMessage(Arg.Any<string>(), InteractionType.Error, InteractionResponses.OK);

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.RenameFolder(string, string)"/> method returns false when the name is invalid.
        /// </summary>
        [Test]
        public void TestRenameFolderWhenNameIsInvalid()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            Assert.False(presenter.RenameFolder("Workspace/Henry Draper Catalog/Charts", string.Empty));

            controller.Received(1).ShowMessage(Arg.Any<string>(), InteractionType.Error, InteractionResponses.OK);

            port.DidNotReceive().UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Rename(string)"/> method works correctly when provided with a folder key.
        /// </summary>
        [Test]
        public void TestRenameGivenAFolderKey()
        {
            var presenter = CreatePresenter(view, workspace);

            var path = "Workspace/Henry Draper Catalog/Charts";

            presenter.Rename(path);

            view.Received(1).EditNodeLabel(path);
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Rename(string)"/> method works correctly when provided with the workspace key.
        /// </summary>
        [Test]
        public void TestRenameGivenTheWorkspaceKey()
        {
            var presenter = CreatePresenter(view, workspace);

            presenter.Rename("Workspace");

            view.Received(1).SetNodeText("Workspace", "Workspace-1");
            view.Received(1).EditNodeLabel("Workspace");
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.RenameWorkspace(string)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestRenameWorkspace()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            Assert.True(presenter.RenameWorkspace("Workspace-2"));

            var filename = Path.Combine(GetTempPath(), "Workspace-2.slw");

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(dto => dto.FileName == filename));
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.RenameWorkspace(string)"/> method returns false when the name is invalid.
        /// </summary>
        [Test]
        public void TestRenameWorkspaceWhenNameIsInvalid()
        {
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            Assert.False(presenter.RenameWorkspace(string.Empty));

            controller.Received(1).ShowMessage(Arg.Any<string>(), Arg.Is(InteractionType.Error), Arg.Is(InteractionResponses.OK));

            port.Received(0).UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.RenameWorkspace(string)"/> method returns false when a workspace with the same name already exists.
        /// </summary>
        [Test]
        public void TestRenameWorkspaceWhenWorkspaceAlreadyExists()
        {
            var filename = Path.Combine(GetTempPath(), "Workspace-2.slw");

            if (!File.Exists(filename))
            {
                File.Copy(GetPath("Workspace-1.slw"), filename);
            }
            
            var port = Substitute.For<IWorkspaceOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            Assert.False(presenter.RenameWorkspace("Workspace-2"));

            controller.Received(1).ShowMessage(Arg.Any<string>(), Arg.Is(InteractionType.Error), Arg.Is(InteractionResponses.OK));

            port.Received(0).UpdateWorkspace(Arg.Any<WorkspaceDTO>());
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.SetSelectedFolder(string)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestSetSelectedFolder()
        {
            var workspace = Substitute.For<IWorkspace>();

            var project = "Workspace/Project";

            var presenter = CreatePresenter(view, workspace);

            presenter.SetSelectedFolder(project);

            workspace.Received(1).SetSelectedFolder(project);
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.SetSelectedFolder(string)"/> method works correctly when given a database node key.
        /// </summary>
        [Test]
        public void TestSetSelectedFolderWithDatabaseNodeKey()
        {
            var workspace = Substitute.For<IWorkspace>();

            var project = "Workspace/Project";

            workspace.HasProject(project).Returns(true);

            var presenter = CreatePresenter(view, workspace);

            presenter.SetSelectedFolder("Workspace/Project/Database");

            workspace.Received(1).SetSelectedFolder(project);
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.Synchronise()"/> method works correctly.
        /// </summary>
        [Test]
        public void TestSynchronise()
        {
            var id = "6E82FF05-3C75-4A59-95D3-AF176EF2571E";

            var presenter = CreatePresenter(view, workspace);

            presenter.Synchronise();

            view.Received(1).FocusOnSelectedNode();

            view.Received(1).SelectNode(id);
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.UpdateDocument(WorkspaceDTO, string)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestUpdateDocument()
        {
            var port = Substitute.For<IApplicationOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var id = "19542B1A-36A5-494F-B6B0-CB562FA36CAC";

            var filename = "Test.slw";

            var dto = new WorkspaceDTO()
            {
                FileName = filename
            };

            presenter.UpdateDocument(dto, id);

            port.Received(1).UpdateDocument(Arg.Is<WorkspaceDTO>(ws => ws.FileName == filename), id);
        }

        /// <summary>
        /// Test that the <see cref="WorkspaceExplorerViewPresenter.UpdateWorkspace(WorkspaceDTO)"/> method works correctly.
        /// </summary>
        [Test]
        public void TestUpdateWorkspace()
        {
            var port = Substitute.For<IApplicationOutputPort>();

            var presenter = CreatePresenter(view, workspace, port);

            var filename = "Test.slw";

            var dto = new WorkspaceDTO()
            {
                FileName = filename
            };

            presenter.UpdateWorkspace(dto);

            port.Received(1).UpdateWorkspace(Arg.Is<WorkspaceDTO>(ws => ws.FileName == filename));
        }
    }
}