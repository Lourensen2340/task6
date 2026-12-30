namespace task6.Mondels
{
    public sealed record MoviesPageResponseDto(
    int Page,
    int PageSize,
    string Seed,
    string Locale,
    double LikesAverage,
    double ReviewsAverage,
    MovieDto[] Items);
}
