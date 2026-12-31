using System.Linq.Expressions;
using Avalonia.Controls;
using UmlAiGen.Sdk.Automation;

namespace UmlAiGen.Sdk.Extensions;

public static class ComponentAutomationExtensions
{
    extension<TPage, TVm>(ComponentAutomation<TPage, TVm> page)
        where TPage : Control
        where TVm : class
    {
        public Task ClickCommand(Expression<Func<TVm, object>> command)
        {
            var commandValue = command.Compile()(page.Vm);
            return page.Click(new PropertySelector(
                Button.CommandProperty,
                c => ReferenceEquals(c, commandValue)));
        }

        public Task Fill(Expression<Func<TVm, object?>> property, string text) =>
            page.Fill(new BindingPathSelector<TVm>(TextBox.TextProperty, property), text);

        public Task<IReadOnlyList<TItem>> Items<TItem>(
            Expression<Func<TVm, IEnumerable<TItem>>> items)
        {
            var bound = Expression.Lambda<Func<TVm, object?>>(
                Expression.Convert(items.Body, typeof(object)),
                items.Parameters);
            return page.Items<TItem>(
                new BindingPathSelector<TVm>(DataGrid.ItemsSourceProperty, bound));
        }

        public Task SelectRow<TItem>(
            Expression<Func<TVm, IEnumerable<TItem>>> items,
            Func<TItem, bool> match)
        {
            var bound = Expression.Lambda<Func<TVm, object?>>(
                Expression.Convert(items.Body, typeof(object)),
                items.Parameters);
            return page.SelectRow(
                new BindingPathSelector<TVm>(DataGrid.ItemsSourceProperty, bound),
                match);
        }
    }
}
