#!/bin/sh
morsels="$(dirname "$(dirname "$(realpath "$0")")")"
make -C "$morsels" Snippets/REPL.csx
command -v csharprepl || dotnet tool install -g csharprepl
jetbrains="2026.2.0"

if [ -e "$HOME/.nuget/packages/jetbrains.annotations/$jetbrains/lib/netstandard2.0/JetBrains.Annotations.dll" ]; then
    exec csharprepl -r "$HOME/.nuget/packages/jetbrains.annotations/$jetbrains/lib/netstandard2.0/JetBrains.Annotations.dll" "$morsels/Snippets/REPL.csx"
else
    exec csharprepl -r "nuget: JetBrains.Annotations, $jetbrains" "$morsels/Snippets/REPL.csx"
fi
