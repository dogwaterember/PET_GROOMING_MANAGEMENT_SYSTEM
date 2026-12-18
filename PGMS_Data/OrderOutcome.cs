namespace PGMS_Data
{
    // Lets the Data layer say *why* a checkout failed without choosing the message.
    public enum OrderOutcome
    {
        Placed,
        OutOfStock,
        Error
    }
}