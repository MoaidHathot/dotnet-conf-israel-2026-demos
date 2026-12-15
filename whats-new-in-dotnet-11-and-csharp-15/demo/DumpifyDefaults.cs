using System.Runtime.CompilerServices;

static class DumpifyDefaults
{
    [ModuleInitializer]
    internal static void RenderCollectionsAsColumns()
        => DumpConfig.Default.TableConfig.SetLayoutWhen(context => context.IsCollectionElement, TableLayout.Horizontal);
}
