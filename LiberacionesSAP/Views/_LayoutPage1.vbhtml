<!DOCTYPE html>

<html>
<head>
    <meta name="viewport" content="width=device-width" />
    <title>@ViewData("Title")</title>
    <link href="~/styles/fontawesome-all.css" rel="stylesheet" />
    <link href="~/styles/style.css" rel="stylesheet" />
    <link href="~/styles/spin.css" rel="stylesheet" />
    <script type="text/javascript" src="@Url.Content("~/Scripts/spin.js")"></script>
</head>
<body>
    <div>
        @RenderBody()
    </div>
    @*@Scripts.Render("~/bundles/jquery")*@
    @Scripts.Render("~/bundles/bootstrap")
    @RenderSection("scripts", required:=False)
</body>
</html>