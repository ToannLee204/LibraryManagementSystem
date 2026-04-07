using InternProject.Library.Authors.Dto;
using InternProject.Library.Categories.Dto;
using InternProject.Library.Publishers.Dto;
using System.Collections.Generic;

public class BookIndexViewModel
{
    public IReadOnlyList<AuthorDto> Authors { get; set; }
    public IReadOnlyList<PublisherDto> Publishers { get; set; }
    public IReadOnlyList<CategoryDto> Categories { get; set; }
}