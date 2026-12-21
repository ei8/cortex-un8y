namespace ei8.Cortex.Un8y.Port.Adapter.UI.Views
{
    public interface IProjectService
    {
        event EventHandler ProjectChanged;
     
        event EventHandler ProjectChanging;

        void SetProject(Project project);

        Project? GetProject();
    }
}
