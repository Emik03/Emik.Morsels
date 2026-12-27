# Strict No LLM / No AI Policy

While I do appreciate when people reach out to help, or to give suggestions, I ask that you respect the following:

Do not contribute if you plan to make any use of Artificial Intelligence (AI), specifically involving Large Language Models (LLMs), or other Generative AI such as Image Diffusion.

- If a bug report is submitted, and either the bug was discovered using AI, or the report itself written with AI, it will be ignored.

- If an issue or pull request is found to be remotely AI-assisted, it will be closed immediately.

All of this is non-negotible and is applied broadly with zero exceptions.

# Other Rules

Be civil and respectful.

Adhere to the code style of the project as closely as possible.

- It is acceptable for new code to have inconsistent formatting, but you may not reformat existing code in a style inconsistent with the project.

Keep your diffs reasonably-sized. I do not mind receiving larger changes, but changes should not span across most of the project.

Keep your language inclusive, especially in source code. You can use a tool such as [woke](https://docs.getwoke.tech) as a linter.

Any new feature should not compromise on cross-platform compatibility, or cross-framework compatibility. Use preprocessors and runtime checks as needed.

- This includes the playground project `./Project`, which must successfully compile when any feature is implemented.

- Under .NET 9, all code must compile without the need for any of the project's polyfills.

- Changes within `./Compile` must still allow `./Shell/csr.sh` to run successfully, which includes having `./Snippets/REPL.csx` be a valid C# script file.

- Changes within `./Compile` or `./Content` must be aware of the existing projects that rely on these files.

- Breaking changes are allowed, but you must ensure that projects using Emik.Morsels work on the latest commit at the time of its creation to reduce having to figure out which commit to checkout.

This project is first-and-foremost a development-time dependency. As a result, all code must be marked internal. You can still make use of interfaces to have instances passed externally.

- If possible, keep the number of references to other classes minimized, and isolate your feature in an internal class. This allows `Absence.Fody` to tree-shake entire classes to keep binaries smaller.

- Avoid making any changes that adds more steps to setting the project up. It is a long term goal to eventually make this meta-project as painless to setup as possible, and by extension any project that depends on this.
