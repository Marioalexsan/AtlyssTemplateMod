# BepInEx Template Mod

This is a BepInEx mod template for Atlyss that can also be used to package and publish mods to Thunderstore using `tcli`.

You'll need to install the .NET 10 SDK (or later) for this template.

# Creating a new project from the template

You can download this project from GitHub as a ZIP and unpack it in a folder.

You can also clone it with Git. Make sure to delete the `.git` folder after cloning, since otherwise it will try to
pull and push to this repository:
```sh
git clone https://github.com/Marioalexsan/AtlyssTemplateMod.git
cd AtlyssTemplateMod/
rm -r .git
```

Next, update your project by following these steps:
1. In `Directory.Build.props`, set `ManagedDir` to the path of the `ATLYSS_Data/Managed` folder from your game installation.
2. Rename the following folders and files so they refer to your mod:
   - `TemplateMod/TemplateMod.csproj`
     - In it, change `AssemblyName`, `RootNamespace` and `AssemblyTitle` to reference the new mod name, and your nickname.
   - `TemplateMod/TemplateMod.cs`
     - Also rename the `TemplateMod` class in it.
   - `TemplateMod/` folder
   - `TemplateMod.Thunderstore/TemplateMod.Thunderstore.csproj`
     - In it, update the project reference for `TemplateMod.csproj` so that it uses the new name.
   - `TemplateMod.Thunderstore/` folder
   - `TemplateMod.slnx`
     - In it, update the two project references in it so they point to the new paths.
3. Go to the Thunderstore project in the solution, and edit `thunderstore.toml`:
   - Set `namespace` to your Thunderstore team's name.
   - Set `name` to the name that you want to use for your Thunderstore package.
   - Set `description` to a short text that tells people about your mod.
   - Set `websiteUrl` to your GitHub repo, your own website, or remove it if you don't have one.
   - If your mod has NSFW content, set `containsNsfwContent` to `true`.
   - If you have any dependencies on Thunderstore packages, you can add them under `[package.dependencies]`.
   - If you need to bundle any additional files, you can do so by adding more `[[build.copy]]` entries.

# Building your project

It's as simple as:
```sh
# Remove verbosity if you don't want to see tcli output
dotnet build --verbosity detailed
```

This will build your project, and also build a Thunderstore package under `_Thunderstore/`.

# Distributing on Thunderstore

First of all, make sure to increment the `ModVersion` property from `Directory.Build.props` and `thunderstore.toml`
in the Thunderstore project!

Afterwards, you should probably update these files from the Thunderstore project:
- `README.md`, describe your mod and its features in there.
- `CHANGELOG.md`, add a new entry for your new version and describe the changes you made to the mod in it.
- `icon.png`, make sure this is a custom icon and not the default one!

You can then build your mod and distribute it on Thunderstore by uploading the generated ZIP package from `_Thunderstore/`.

If you feel adventurous, you can also upload it directly using `tcli publish`, and a service account token.
```sh
cd TemplateMod.Thunderstore
tcli publish --token $YOUR_SERVICE_TOKEN
```

If you use this method, make sure to treat your service token as a password, and store it safely (like `kwallet` on Linux).

# Testing locally using r2modman

You can use the "Import local mod" in r2modman options to import your generated ZIP package.

This allows you to test your mod, and check that it will work properly for people who install it from Thunderstore.

![](https://raw.githubusercontent.com/Marioalexsan/marioalexsan.github.io/refs/heads/master/assets/atlyss/templatemod/localinstall.png)

# Additional resources

You can also look at these templates if you want other options:
- [Lethal Company Modding template](https://github.com/LethalCompanyModding/LCM-Template-TSPublishing)
- [ATLYSS-Template](https://github.com/Nestorboy/ATLYSS-Template) by [Nestorboy](https://github.com/Nestorboy)

# Contributors

- [nyxical420](https://github.com/nyxical420)