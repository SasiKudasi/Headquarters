using Core.Shared.ResultModels;

namespace Core.Shared.Entities;

public abstract class Entity <TId>
{
    public TId Id { get; protected set; }

    private ErrorModel? _error;

    public bool IsValid => _error == null;
    protected void SetError(ErrorModel error)
    {
        _error = error;
    }
    public ErrorModel? Error => _error;
}
