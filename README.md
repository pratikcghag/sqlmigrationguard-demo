# SqlMigrationGuard demo

A small EF Core project with [SqlMigrationGuard](https://github.com/pratikcghag/SqlMigrationGuard) on its pull requests.

**[Open the example pull request](https://github.com/pratikcghag/sqlmigrationguard-demo/pull/1)**: it builds and looks like a normal cleanup, but four of its changes are risky in production. The check fails, and a comment says why and what to do instead.

## How it is set up

- [`.github/workflows/sqlguard.yml`](.github/workflows/sqlguard.yml) runs the check on pull requests that change a migration.
- [`.sqlguard.json`](.sqlguard.json) has the settings.
- [`.sqlguard.baseline.json`](.sqlguard.baseline.json) lists the old findings. `DropOrderNotes` dropped a column long ago, so nobody needs to hear about it again.

The workflow and the settings came from one command, the baseline from another:

```bash
sqlguard init --dialect sqlserver --github-action
sqlguard baseline .
```

## Try it yourself

```bash
dotnet tool install -g SqlMigrationGuard
git clone https://github.com/pratikcghag/sqlmigrationguard-demo
cd sqlmigrationguard-demo
git switch clean-up-orders
sqlguard scan .
```

It doesn't connect to a database, and neither does the demo.

To add it to your own project, follow the [guide for existing projects](https://github.com/pratikcghag/SqlMigrationGuard/blob/main/docs/existing-project.md).
