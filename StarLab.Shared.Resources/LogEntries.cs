namespace StarLab.Shared
{
    /// <summary>
    /// A static class containing the string constants used to create information and warning log entries. Error messages should be logged directly using the information provided by the <see cref="Exception">.
    /// </summary>
    public static class LogEntries
    {
        public const string StartingApplication = "Starting the application.";

        /// <summary>
        /// Builds an ActiveViewChanged log entry for the specified views.
        /// </summary>
        /// <param name="oldView">The ID of the old view.</param>
        /// <param name="newView">The ID of the new view.</param>
        /// <returns>The required log entry.</returns>
        public static string ActiveViewChanged(object oldView, object newView)
        {
            return $"The active view has changed from {oldView} to {newView}.";
        }

        /// <summary>
        /// Builds an OpeningWorkspace log entry for the specified workspace file.
        /// </summary>
        /// <param name="filename">The path to the workspace file.</param>
        /// <returns>The required log entry.</returns>
        public static string OpeningWorkspace(string filename)
        {
            return $"Opening workspace '{filename}'";
        }

        /// <summary>
        /// Builds an OverlayCouldNotBeAdded log entry for the specified overlay.
        /// </summary>
        /// <param name="name">The name of the overlay.</param>
        /// <returns>The required log entry.</returns>
        public static string OverlayCouldNotBeAdded(string name)
        {
            return $"The overalay '{name}' could not be added to the chart";
        }

        /// <summary>
        /// Builds a PresenterAttached log entry for the specified presenter.
        /// </summary>
        /// <param name="type">The presenter type name.</param>
        /// <param name="name">The view name</param>
        /// <param name="id">The view ID.</param>
        /// <returns>The required log entry.</returns>
        public static string PresenterAttached(Type type, string name, object id)
        {
            return $"The {type.Name}({name} ({id})) has been attached.";
        }

        /// <summary>
        /// Builds a PresenterAttached log entry for the specified presenter.
        /// </summary>
        /// <param name="type">The presenter type name.</param>
        /// <param name="name">The view name</param>
        /// <returns>The required log entry.</returns>
        public static string PresenterAttached(Type type, string name)
        {
            return $"The {type.Name}({name}) has been attached.";
        }

        /// <summary>
        /// Builds a PresenterAttached log entry for the specified presenter.
        /// </summary>
        /// <param name="type">The presenter type name.</param>
        /// <returns>The required log entry.</returns>
        public static string PresenterAttached(Type type)
        {
            return $"The {type.Name} has been attached.";
        }

        /// <summary>
        /// Builds a PresenterDetached log entry for the specified presenter.
        /// </summary>
        /// <param name="type">The presenter type name.</param>
        /// <param name="name">The view name</param>
        /// <param name="id">The view ID.</param>
        /// <returns>The required log entry.</returns>
        public static string PresenterDetached(Type type, string name, object id)
        {
            return $"The {type.Name}({name} ({id})) has been detached.";
        }

        /// <summary>
        /// Builds a PresenterDetached log entry for the specified presenter.
        /// </summary>
        /// <param name="type">The presenter type name.</param>
        /// <param name="name">The view name</param>
        /// <returns>The required log entry.</returns>
        public static string PresenterDetached(Type type, string name)
        {
            return $"The {type.Name}({name}) has been detached.";
        }

        /// <summary>
        /// Builds a PresenterDetached log entry for the specified presenter.
        /// </summary>
        /// <param name="type">The presenter type name.</param>
        /// <returns>The required log entry.</returns>
        public static string PresenterDetached(Type type)
        {
            return $"The {type.Name} has been detached.";
        }

        /// <summary>
        /// Builds a PresenterInitialised log entry for the specified presenter.
        /// </summary>
        /// <param name="type">The presenter type name.</param>
        /// <param name="name">The view name.</param>
        /// <param name="id">The view ID.</param>
        /// <returns>The required log entry.</returns>
        public static string PresenterInitialised(Type type, string name, object id)
        {
            return $"The {type.Name}({name} ({id})) has been initialised.";
        }

        /// <summary>
        /// Builds a PresenterInitialised log entry for the specified presenter.
        /// </summary>
        /// <param name="type">The presenter type name.</param>
        /// <param name="name">The view name.</param>
        /// <returns>The required log entry.</returns>
        public static string PresenterInitialised(Type type, string name)
        {
            return $"The {type.Name}({name}) has been initialised.";
        }

        /// <summary>
        /// Builds a PresenterInitialised log entry for the specified presenter.
        /// </summary>
        /// <param name="type">The presenter type name.</param>
        /// <returns>The required log entry.</returns>
        public static string PresenterInitialised(Type type)
        {
            return $"The {type.Name} has been initialised.";
        }

        /// <summary>
        /// Builds a QueryPerformance log entry for the specified presenter.
        /// </summary>
        /// <param name="query">The query that was executed.</param>
        /// <param name="rows">The number of rows retrieved.</param>
        /// <param name="time">The time taken in milliseconds.</param>
        /// <returns>The required log entry.</returns>
        public static string QueryPerformance(string? query, long rows, long time)
        {
            if (!string.IsNullOrEmpty(query))
            {
                return $"Performance Benchmarking: {rows} rows retrieved in {time} ms by the query {query}";
            }

            return $"Performance Benchmarking: {rows} rows retrieved in {time} ms.";
        }

        /// <summary>
        /// Builds a SavingWorkspace log entry for the specified workspace file.
        /// </summary>
        /// <param name="filename">The path to the workspace file.</param>
        /// <returns>The required log entry.</returns>
        public static string SavingWorkspace(string filename)
        {
            return $"Saving workspace '{filename}'";
        }

        /// <summary>
        /// Builds an ServiceInitialised log entry for the specified service.
        /// </summary>
        /// <param name="type">The service type name.</param>
        public static string ServiceInitialised(Type type)
        {
            return $"The {type.FullName ?? type.Name} has been initialised.";
        }

        /// <summary>
        /// Builds a ViewClosed log entry for the specified document.
        /// </summary>
        /// <param name="id">The document ID.</param>
        /// <param name="name">The document name.</param>
        /// <returns>The required log entry.</returns>
        public static string ViewClosed(object id, string name)
        {
            return $"The document {name} ({id}) has been closed.";
        }

        /// <summary>
        /// Builds a ViewClosed log entry for the specified view.
        /// </summary>
        /// <param name="view">The view name.</param>
        /// <returns>The required log entry.</returns>
        public static string ViewClosed(string view)
        {
            return $"The {view} has been closed.";
        }

        /// <summary>
        /// Builds a ViewCreated log entry for the specified document.
        /// </summary>
        /// <param name="id">The document ID.</param>
        /// <param name="name">The document name.</param>
        /// <returns>The required log entry.</returns>
        public static string ViewCreated(object id, string name)
        {
            return $"The document {name} ({id}) has been created.";
        }

        /// <summary>
        /// Builds a ViewCreated log entry for the specified view.
        /// </summary>
        /// <param name="view">The view name.</param>
        /// <returns>The required log entry.</returns>
        public static string ViewCreated(string view)
        {
            return $"The {view} view has been created.";
        }
    }
}
