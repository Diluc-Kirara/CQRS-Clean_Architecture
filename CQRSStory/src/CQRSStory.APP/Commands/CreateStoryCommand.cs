using MediatR;

namespace CQRSStory.APP.Commands;

public record CreateStoryCommand(
    string Title,
    string Author,
    string Genre,
    string Language,
    int CharactersCount,
    int Chapters,
    DateTime PublishedDate,
    string Summary,
    double Rating,
    string Type
) : IRequest<long>;