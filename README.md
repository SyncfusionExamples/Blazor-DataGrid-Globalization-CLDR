# Blazor DataGrid Globalization in Blazor WebAssembly App

A sample Blazor WebAssembly application demonstrating how to localize and globalize the [Blazor DataGrid](https://www.syncfusion.com/blazor-components/blazor-datagrid) component using `de-DE` culture and German localization resources.

## Overview

This repository demonstrates best practices for configuring globalization and localization for the Syncfusion Blazor DataGrid in a Blazor WebAssembly application. The sample includes various configurations and features such as:

- **German (`de-DE`) culture configuration** (Dates, numbers, and EUR currency formatting)
- **Custom Syncfusion localization** (`ISyncfusionStringLocalizer` backed by `.resx` resource files)
- **Interactive DataGrid features** (Sorting, grouping, and paging enabled)
- **Fluent 2 theme** (Styled with `Syncfusion.Blazor.Themes` Fluent 2 stylesheet)

The application is built on .NET 10 with Blazor WebAssembly and demonstrates localized DataGrid rendering.

## Features

- **Culture-Aware Formatting** - Displays `OrderDate` in `yMd` format and `Freight` in `C2` currency format for `de-DE`
- **Localized Grid UI Text** - Translates DataGrid UI strings using `SyncfusionBlazorLocalization.de.resx`
- **Sorting** - Interactive column sorting across order records
- **Grouping** - Drag-and-drop column grouping with localized group drop area text
- **Paging** - Built-in pagination for order data
- **Fluent 2 Theme** - Modern UI styled with Syncfusion Fluent 2 theme

## Prerequisites

* [.NET SDK 10.0](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) or later
* [Visual Studio 2026](https://visualstudio.microsoft.com/downloads/) or [Visual Studio Code](https://code.visualstudio.com/)

## Run with Visual Studio

**Visual Studio 2026**:

* Checkout this project to a location in your disk.
* Open the project (`BlazorApp1.csproj`) file.
* Restore the NuGet packages.
* Run the project.

**Visual Studio Code**:

* Clone or download this repository.
* Open the repository folder in Visual Studio Code.
* Open the integrated terminal.
* Ensure that you are in the repository root directory where the `BlazorApp1.csproj` file is located.
* Restore the project dependencies:

```bash
dotnet restore
```

* Run the application:

```bash
dotnet run
```

## References

**Documentation**: https://help.syncfusion.com/grid-sdk/blazor/data-grid/global-local

**Online examples**: https://blazor.syncfusion.com/demos/datagrid/default-functionalities?theme=fluent2
