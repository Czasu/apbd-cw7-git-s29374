using System.ComponentModel.DataAnnotations;

namespace MiniHelpdesk.Web.ViewModels;

public class CreateTicketViewModel
{
    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required.")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "First comment is required.")]
    public string FirstCommentContent { get; set; } = string.Empty;
}
