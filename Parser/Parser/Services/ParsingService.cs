using AngleSharp.Html.Parser;
using DataBase.Models;

namespace Parser.Services
{
    public class ParsingService(IConfiguration config)
    {
        private readonly IConfiguration _config = config;
        public async Task<Flat> Parse(string uri)
        {

            using HttpClient client = new HttpClient();

            string htmlContent = await client.GetStringAsync(uri);

            HtmlParser _parser = new();
            var document = _parser.ParseDocument(htmlContent);
            var stringPrice = document.QuerySelector($".{_config["ParserSettongs:Selectors:PriceSelector"]}")?.TextContent?.Trim();
            var price = int.Parse(new string(stringPrice?.Where(char.IsDigit).ToArray()));
            var description = document.QuerySelector($".{_config["ParserSettongs:Selectors:DescriptionSelector"]}")?.TextContent?.Trim();
            
            return new Flat()
            {
                Link = uri,
                Price = price,
                Description = description
            };
        }
    }
}
