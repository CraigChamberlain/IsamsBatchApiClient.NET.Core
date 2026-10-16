public abstract class AuthoredEntity : DatedEntity
{
    /// <summary>
    /// Gets or sets the user code of the last user to update or create this record.
    /// </summary>
    public required string Author { get; set; }
}
