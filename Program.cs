using Aspose.Pdf;
using Aspose.Pdf.Text;

var doc = new Document();
var page = doc.Pages.Add();

var fontFile = Path.Combine("NotoSansOriya-VariableFont_wdth,wght.ttf");
using var fs = new FileStream(fontFile, FileMode.Open, FileAccess.Read);
Font font = FontRepository.OpenFont(fs, 0);

var title = new TextFragment("ନମସ୍କାର");
title.TextState.Font = font;
title.TextState.FontSize = 18;
//title.TextState.FontStyle = FontStyles.Bold | FontStyles.Italic;
page.Paragraphs.Add(title);

var sampleText = @"
ନମସ୍କାର! ଏହା ଏକ ଓଡ଼ିଆ ଭାଷାର PDF ଫାଇଲ |
ଏହା Aspose.PDF .NET ବ୍ୟବହାର କରି ତିଆରି କରାଯାଇଛି |
ଓଡ଼ିଆ ଭାରତର ଓଡ଼ିଶା ରାଜ୍ୟର ସରକାରୀ ଭାଷା |
";

var tf = new TextFragment(sampleText);
tf.TextState.Font = font;
tf.TextState.FontSize = 14;
page.Paragraphs.Add(tf);

var subtitle = new TextFragment("Sample Oriya words:");
subtitle.TextState.Font = font;
subtitle.TextState.FontSize = 16;
page.Paragraphs.Add(subtitle);

var words = new[] {
    "ପାଣି (water)", "ଖାଦ୍ୟ (food)", "ବହି (book)",
    "ଗଛ (tree)", "ନଦୀ (river)", "ପାହାଡ଼ (mountain)"
};
foreach (var word in words)
{
    var wf = new TextFragment("  - " + word);
    wf.TextState.Font = font;
    wf.TextState.FontSize = 12;
    page.Paragraphs.Add(wf);
}

var outputPath = System.IO.Path.GetFullPath(
    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "OriyaSample.pdf"));
doc.Save(outputPath);
Console.WriteLine($"PDF created at: {outputPath}");
