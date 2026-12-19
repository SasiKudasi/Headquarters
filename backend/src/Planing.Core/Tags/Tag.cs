using Core.Shared.Entities;
using Core.Shared.ResultModels;

namespace Planing.Core.Tags;

public class Tag : Entity<Guid>
{
    public const int TagMaxLength = 100;
    public string Name { get; private set; } = string.Empty;
    private Tag(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }

    public static Tag Create(string name)
    {
        var tag = new Tag(name);
        ValidateTag(tag);
        return tag;
    }


    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > TagMaxLength)
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "Invalid tag name"));
            return;
        }

        Name = name;
    }

    public static void ValidateTag(Tag tag)
    {
        if (string.IsNullOrWhiteSpace(tag.Name) || tag.Name.Length > TagMaxLength)
        {
            tag.SetError(new ErrorModel(ErrorType.ValidationError, "Invalid tag name"));
            return;
        }
    }
}
