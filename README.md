# PTCG Deck List PDF

Web app that takes a Pokémon TCG deck list (the format you get from PTCG Live / pkmn.gg "copy to clipboard") and fills the official Play! Pokémon tournament deck registration sheet.

Runs entirely in the browser — Blazor WebAssembly, no backend, deployed to GitHub Pages on every push to `main`.

## Local development

```bash
dotnet run --project src/PtcgForm.Web
```

Open <http://localhost:5173> (or whichever port `dotnet` prints).

## Input format

Paste output from a Pokémon TCG deck exporter (PTCG Live, pkmn.gg, Limitless):

```
Pokémon: 9
3 Mega Lopunny ex PFL 84
2 Buneary PRE 83
...

Trainer: 18
4 Lillie's Determination MEG 119
...

Energy: 4
3 Spiky Energy JTG 159
...

Total Cards: 60
```

A sample is bundled — click **Load sample** to populate the textarea.

## How it works

1. Parses the pasted text into Pokémon / Trainer / Energy sections.
2. Loads the [official Play! Pokémon deck registration PDF](https://www.pokemon.com/static-assets/content-assets/cms2/pdf/play-pokemon/rules/play-pokemon-deck-list-85x11.pdf) bundled as a static asset.
3. Uses [PdfSharpCore](https://github.com/ststeiger/PdfSharpCore) to overlay the parsed entries onto the form at the correct cell coordinates, with [Roboto](https://github.com/googlefonts/roboto) as the embedded font.
4. Triggers a browser download of the filled PDF.

## Form capacity

The Play! Pokémon form has fixed-size sections:

| Section | Rows |
|---------|-----:|
| Pokémon | 9    |
| Trainer | 18   |
| Energy  | 4    |

Decks exceeding any section's capacity will be truncated with a warning shown in the UI.

## Deployment

Pushes to `main` trigger `.github/workflows/deploy.yml`, which publishes the WASM bundle to GitHub Pages.

To enable Pages on a new fork:

1. Repo Settings → Pages → Source = **GitHub Actions**.
2. Push to `main`. The workflow rewrites `<base href>` to `/<repo-name>/` automatically.
