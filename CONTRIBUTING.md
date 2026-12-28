# Compass Contribution

Welcome fellow cartographers, and thank you for helping with The Compass Project. Bug reports, tweaks, and new features are all welcome!

> SERIALISER NOTICE:<br>
If you work on the serialiser, **please ensure maps correctly deserialise/serialise before making a pull request**. Always work on copied versions of maps to avoid corruption due to possible serialiser bugs.

## Bug reports

Search existing issues first. If it's new, please create a new issue and include:

- Your operating system, window manager (if applicable), and Compass version
- Steps to reproduce the bug
- What you expected to happen
- Logs/stacktraces (if applicable)
- Any relevant files (if applicable)

Report security issues privately to @daxcr on Discord.

## Building

You'll need the .NET 11 SDK.

```sh
git clone https://github.com/CompassEditor/Compass.git
cd Compass
git submodule update --init --recursive
dotnet build # For building
dotnet run # For building and running
```

## Style guide

- `PascalCase` for types and namespaces
- Use descriptive names for methods and properties (I'll let you get away with `i` in a for loop though)
- Do not use heavy nesting. Ideally, your code should not have more than 3 levels of indentation in a method; return early instead
- Use comments to explain "why", not "how"

## Pull requests

- Keep each PR to one change
- Explain what changed and why, and link any related issue
- Include a screenshot or video for UI changes
- Don't have a diffstat that looks like a Balatro score
- Refer to the serialiser notice at the top of this document

## LLM usage

Using AI to write some code is ok, just ensure you're responsible for what the model outputs.

## Licensing

By contributing, you agree that your work is released under the project's [LICENSE](LICENSE). Only use code you're allowed to share and credit where appropriate.
