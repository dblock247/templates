namespace Jetpack.Idp.Persistence.Domain.Abstractions;

public interface IConcurrencyAware
{
    string ConcurrencyStamp { get; set; }
}
