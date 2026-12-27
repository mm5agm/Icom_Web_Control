namespace Icom_Web_Control;

/// <summary>
/// Size limits for the Memories page, which posts every memory row in one
/// form. ASP.NET Core stops at 1024 form fields by default, so from 69
/// memories on, Add, Delete and Save all failed with a bare HTTP 400 and no
/// explanation. YWC had the same (#167) and has the same class.
/// </summary>
public static class WebFormLimits
{
    /// <summary>
    /// Fields each row posts at most: nineteen names, two of which (RxClarOn,
    /// TxClarOn) post twice when ticked. MemoriesFormSizeTests counts the
    /// real page against this.
    /// </summary>
    public const int MemoryRowFields = 21;

    /// <summary>
    /// Memories the page must handle. The IC-7100 holds 495, and the ADIF
    /// import makes one for each frequency and mode in a log.
    /// </summary>
    public const int SupportedMemoryRows = 1_000;

    /// <summary>FormOptions.ValueCountLimit, with room for the page's other fields.</summary>
    public const int ValueCountLimit = (MemoryRowFields * SupportedMemoryRows) + 1_024;

    /// <summary>
    /// MvcOptions.MaxModelBindingCollectionSize, also 1024 by default. Above
    /// the rows <see cref="ValueCountLimit"/> lets in, because going over
    /// this one throws.
    /// </summary>
    public const int ModelBindingCollectionSize = 2_000;
}
