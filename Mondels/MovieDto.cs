namespace task6.Mondels
{
    public sealed record MovieDto(
    int SequenceIndex,
    string Title,
    string[] Actors,
    int Year,
    string Genre,
    int Likes,
    ReviewDto[] Reviews,
    TrailerRecipeDto Trailer);
}