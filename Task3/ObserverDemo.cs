namespace Lab4.Task3;

public static class ObserverDemo
{
    public static void Run(TextWriter output)
    {
        var page = new HtmlElement("div");
        var button = new HtmlElement("button", "Submit");
        var image = new HtmlElement("img");

        image.SetAttribute("alt", "Demo image");
        image.SetAttribute("src", "/images/logo.png");

        button.AddEventListener("click", args => output.WriteLine($"{args.Target.TagName} handled {args.EventName}"));
        button.AddEventListener("mouseover", args => output.WriteLine($"{args.Target.TagName} is hovered"));
        image.AddEventListener("mouseover", args => output.WriteLine($"Preview activated for {args.Target.Attributes["alt"]}"));

        page.AppendChild(button);
        page.AppendChild(image);

        output.WriteLine(page.Render());
        output.WriteLine("Events:");
        button.Trigger("click");
        button.Trigger("mouseover");
        image.Trigger("mouseover");
    }
}