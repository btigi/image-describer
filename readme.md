image describer
=========

A C#  file based app using OllamaSharp to describe an image using a local vision capable LLM.

## Usage

dotnet app.cs "path to file"


## Configuration

The app reads appconfig.json from the app's directory to set config values:

`OllamaUrl`: http://localhost:11434

`Model`: qwen3-vl:latest

`Prompt`: Describe the image you see


## Licencing

image describer is licensed under the MIT license. Full licence details are available in license.md