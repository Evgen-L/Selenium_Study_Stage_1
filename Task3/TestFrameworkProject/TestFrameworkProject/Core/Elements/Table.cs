using OpenQA.Selenium;
using TestFrameworkProject.Core.Driver;

namespace TestFrameworkProject.Core.Elements;

public class Table : BaseElement
{
    private readonly By _rowLocator;
    private readonly By _cellLocator;

    protected Table(By tableLocator, string name, By rowLocator, By cellLocator) : base(tableLocator, name)
    {
        _rowLocator = rowLocator;
        _cellLocator = cellLocator;
    }

    protected List<IWebElement> GetRows()
    {
        var allRows = DriverManager.Instance.GetDriver()
            .FindElement(_locator)
            .FindElements(_rowLocator);

        return allRows.Where(row =>
            !row.GetAttribute("class").Contains("-padRow") &&
            !string.IsNullOrEmpty(row.Text.Trim())
        ).ToList();
    }

    protected List<IWebElement> GetCellsInRow(IWebElement row)
    {
        return row.FindElements(_cellLocator).ToList();
    }

    protected IWebElement FindRowByValues(params string[] values)
    {
        var rows = GetRows();

        foreach (var row in rows)
        {
            var cells = GetCellsInRow(row);
            var match = true;

            for (int i = 0; i < Math.Min(values.Length, cells.Count); i++)
            {
                if (cells[i].Text != values[i])
                {
                    match = false;
                    break;
                }
            }

            if (match) return row;
        }

        return null;
    }
}