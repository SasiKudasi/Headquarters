using Core.Shared.Entities;
using Core.Shared.ResultModels;

namespace Planing.Core.Categories;

public class Category : Entity<Guid>
{
    public const int CategoryMaxLength = 100;
    public string Name { get; private set; } = string.Empty;
    private Category(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }

    public static Category Create(string name)
    {
        var category = new Category(name);
        ValidateCategory(category);
        return category;
    }


    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > CategoryMaxLength)
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "Invalid category name"));
            return;
        }

        Name = name;
    }

    public static void ValidateCategory(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name) || category.Name.Length > CategoryMaxLength)
        {
            category.SetError(new ErrorModel(ErrorType.ValidationError, "Invalid category name"));
            return;
        }
    }
}
