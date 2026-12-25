module www.projects.index

open Giraffe.ViewEngine
open Page

type ProgrammingLanguage = 
    | CSharp 
    | FSharp
    | FStar 
    | Bash
    | Rust
    | Nix
    | Haskell
    | Draco
    | Lua
    | LaTeX
    | Python

type Value =
    | High
    | Medium
    | Low

type Contribution =
    | Created
    | Major
    | Minor

type ProjectTile =
    { name : string
      url : string
      langs : ProgrammingLanguage list
      value : Value
      contrib : Contribution }

let myProjects = [
    { name = "AngouriMath"; url = "https://am.angouri.org";
    langs = [ CSharp; FSharp ]; value = High; contrib = Created }

    { name = "CodegenAnalysis"; url = "https://github.com/WhiteBlackGoose/CodegenAnalysis";
    langs = [ CSharp ]; value = Medium; contrib = Created }

    { name = "GenericTensor"; url = "https://github.com/asc-community/GenericTensor";
    langs = [ CSharp ]; value = Medium; contrib = Created }

    { name = "HonkPerf.NET"; url = "https://github.com/asc-community/HonkPerf.NET";
    langs = [ CSharp ]; value = Medium; contrib = Created }

    { name = "brownian-motion-chart"; url = "https://github.com/WhiteBlackGoose/brownian-motion-chart";
    langs = [ Rust ]; value = Low; contrib = Created }

    { name = "LambdaCalculusFSharp"; url = "https://lambda.wbg.gg";
    langs = [ FSharp ]; value = High; contrib = Created }

    { name = "FStar.Lib.NET"; url = "https://github.com/WhiteBlackGoose/FStar.Lib.NET";
    langs = [ FStar; FSharp ]; value = Low; contrib = Created }

    { name = "FsMinimalWebpageTemplate"; url = "https://github.com/WhiteBlackGoose/FsMinimalWebpageTemplate";
    langs = [ FSharp ]; value = Low; contrib = Created }

    { name = "json2fs"; url = "https://github.com/WhiteBlackGoose/json2fs";
    langs = [ FSharp ]; value = Medium; contrib = Created }

    { name = "AsmToDelegate"; url = "https://github.com/WhiteBlackGoose/AsmToDelegate";
    langs = [ CSharp; FSharp ]; value = Low; contrib = Created }

    { name = "InductiveVariadics"; url = "https://github.com/WhiteBlackGoose/InductiveVariadics";
    langs = [ CSharp ]; value = Low; contrib = Created }

    { name = "dotnet-proj"; url = "https://github.com/WhiteBlackGoose/dotnet-proj";
    langs = [ FSharp ]; value = Low; contrib = Created }

    { name = "MoreFuncUI"; url = "https://github.com/WhiteBlackGoose/MoreFuncUI";
    langs = [ FSharp ]; value = Low; contrib = Created }

    { name = "UnitsOfMeasure"; url = "https://github.com/WhiteBlackGoose/UnitsOfMeasure";
    langs = [ CSharp ]; value = Low; contrib = Created }

    { name = "tri"; url = "https://github.com/WhiteBlackGoose/tri"; 
    langs = [ Rust ]; value = Medium; contrib = Created }

    { name = "lamca"; url = "https://github.com/WhiteBlackGoose/lamca"; 
    langs = [ Haskell ]; value = Low; contrib = Created }

    { name = "frac-hs"; url = "https://github.com/WhiteBlackGoose/frac-hs"; 
    langs = [ Haskell ]; value = Low; contrib = Created }

    { name = "my-nix"; url = "https://github.com/WhiteBlackGoose/my-nix";
    langs = [ Nix ]; value = Low; contrib = Created }

    { name = "draco-nvim"; url = "https://github.com/Draco-lang/draco-nvim";
    langs = [ Draco; Lua ]; value = Low; contrib = Created }

    { name = "Silk.NET"; url = "https://github.com/dotnet/Silk.NET";
    langs = [ CSharp ]; value = High; contrib = Minor }

    { name = "Plotly.NET"; url = "https://github.com/plotly/Plotly.NET/"; 
    langs = [ FSharp ]; value = High; contrib = Major }

    { name = "nixpkgs"; url = "https://github.com/NixOS/nixpkgs";
    langs = [ Nix ]; value = High; contrib = Minor }

    { name = ".NET Interactive"; url = "https://github.com/dotnet/interactive";
    langs = [ CSharp ]; value = Medium; contrib = Minor }

    { name = "Draco"; url = "https://github.com/Draco-lang/Language-suggestions";
    langs = [ Draco ]; value = Low; contrib = Minor }

    { name = "advanced-git-search"; url = "https://github.com/WhiteBlackGoose/advanced-git-search.nvim";
    langs = [ Lua ]; value = Medium; contrib = Minor }

    { name = "nvim-latex-preconfig"; url = "https://github.com/WhiteBlackGoose/nvim-latex-preconfig";
    langs = [ Lua; LaTeX ]; value = Low; contrib = Created }

    { name = "nvim-web-icons"; url = "https://github.com/nvim-tree/nvim-web-devicons";
    langs = [ Lua ]; value = High; contrib = Minor }

    { name = "orgmode"; url = "https://github.com/nvim-orgmode/orgmode";
    langs = [ Lua ]; value = High; contrib = Minor }

    { name = "TWIN"; url = "https://github.com/phaazon/this-week-in-neovim-contents";
    langs = [ ]; value = High; contrib = Minor }

    { name = "barbar.nvim"; url = "https://github.com/romgrk/barbar.nvim";
    langs = [ Lua ]; value = High; contrib = Minor }

    { name = "magma-nvim"; url = "https://github.com/WhiteBlackGoose/magma-nvim-goose";
    langs = [ Python ]; value = High; contrib = Major }

    { name = "gpt4all.nvim"; url = "https://github.com/WhiteBlackGoose/gpt4all.nvim/";
    langs = [ Lua ]; value = Low; contrib = Major }

    { name = "Libre DISC"; url = "https://disc.wbg.gg";
    langs = [ ]; value = Medium; contrib = Created }

    { name = "germany-finances"; url = "https://finances-de.wbg.gg";
    langs = [ ]; value = Medium; contrib = Created }

    { name = "super-trader"; url = "https://supertrader.wbg.gg";
    langs = [ Rust ]; value = Medium; contrib = Created }

    { name = "travel-map"; url = "https://travel-map.wbg.gg";
    langs = [ ]; value = Medium; contrib = Created }

    { name = "Neobrush"; url = "https://neobrush.wbg.gg";
    langs = [ Rust ]; value = Medium; contrib = Created }

    { name = "Thundergoose"; url = "https://github.com/WhiteBlackGoose/Thundergoose";
    langs = [ Rust ]; value = Medium; contrib = Created }

    { name = "Lumenrift"; url = "https://lumenrift.wbg.gg";
    langs = [ ]; value = Medium; contrib = Created }

    { name = "Afterlight"; url = "https://million-light-years.wbg.gg";
    langs = [ ]; value = Medium; contrib = Created }

    { name = "Skysong"; url = "https://sounds.wbg.gg";
    langs = [ ]; value = Medium; contrib = Created }

    { name = "Fahrpraxis"; url = "https://fahrpraxis.wbg.gg";
    langs = [ ]; value = Medium; contrib = Created }

    { name = "Gleitschirm-Simulator"; url = "https://parasim.wbg.gg";
    langs = [ ]; value = Medium; contrib = Created }

    { name = "Würzburg flyover"; url = "https://wuerzburg.wbg.gg";
    langs = [ ]; value = Medium; contrib = Created }

    { name = "Hamsti"; url = "https://github.com/WhiteBlackGoose/hamsti";
    langs = [ ]; value = Low; contrib = Created }

    { name = "elliptic-curves"; url = "https://github.com/WhiteBlackGoose/elliptic-curves";
    langs = [ Rust ]; value = Low; contrib = Created }
]

let lang2icon = function
    | CSharp  -> www.``static``.media.icons.CSharp
    | FSharp  -> www.``static``.media.icons.FSharp
    | FStar   -> www.``static``.media.icons.FStar
    | Bash    -> www.``static``.media.icons.Bash
    | Rust    -> www.``static``.media.icons.rust
    | Nix     -> www.``static``.media.icons.NixOS
    | Haskell -> www.``static``.media.icons.haskell
    | Draco   -> www.``static``.media.icons.Draco
    | Lua     -> www.``static``.media.icons.lua
    | LaTeX   -> www.``static``.media.icons.LaTeX
    | Python  -> www.``static``.media.icons.python

let projectsListHtml prjList = [
    ul [_style "column-count: 3; list-style-type: none"] [
    for prj in (prjList |> List.sortBy (fun p -> p.name.ToLower())) do
        li [_style "break-inside: avoid"] [
            let ownIcon = www.``static``.media.icons.projectIcon prj.url |> Option.toList
            let ics = ownIcon @ List.map lang2icon prj.langs |> List.map (fun f -> f "15")
            let l = a [_href prj.url; _style "margin-left: 5px"] [ Text prj.name ] 
            match prj.contrib, prj.value with
            | Created, High | Major, High ->
                div [ _style "border-radius: 5px; border: 1px solid gray;" ] [ yield! ics; l ]
            | _, High -> b [] [ yield! ics; l ]
            | _ -> 
                yield! ics
                l
        ]
    ]
]

let html = PageWrap.wrap www.``static``.styles.css {
    title = "List of projects"
    url = "projects"
    filename = "index.html"
    contents = [
        h2 [] [ Text "I made..." ]
        yield! List.filter (fun p -> p.contrib = Created) myProjects |> projectsListHtml

        h2 [] [ Text "My major contributions are..." ]
        yield! List.filter (fun p -> p.contrib = Major) myProjects |> projectsListHtml

        h2 [] [ Text "My minor contributions are..." ]
        yield! List.filter (fun p -> p.contrib = Minor) myProjects |> projectsListHtml
    ]
}
