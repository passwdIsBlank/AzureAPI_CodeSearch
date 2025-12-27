using System.Collections.Generic;

public class TfvcItemsResponse
{
    public List<TfvcItem> Value { get; set; }
}

public class TfvcItem
{
    public string Path { get; set; }
    public bool IsFolder { get; set; }
    public string Url { get; set; }
}