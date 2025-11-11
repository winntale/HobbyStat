using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace HobbyStat.TagHelpers;

[HtmlTargetElement("tags-input")]
public class TagsInputTagHelper : TagHelper
{
    public string AspFor { get; set; } = string.Empty;
    public string Placeholder { get; set; } = "Enter units...";
    public string ExistingTags { get; set; } = "[]";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        output.Attributes.SetAttribute("class", "tags-input-container");

        var html = $@"
            <input type=""text"" class=""form-control tags-input""
                   placeholder=""{HtmlEncoder.Default.Encode(Placeholder)}""
                   data-existing-tags='{ExistingTags}'
                   data-target=""{AspFor}"" />
            <input type=""hidden"" name=""{AspFor}"" id=""{AspFor}"" />
            <div class=""tags-container mt-2""></div>";
        
        output.Content.SetHtmlContent(html);
    }
}