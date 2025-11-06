using NUnit.Framework;

// Enable parallel execution at the fixture level
// This allows different test fixtures to run in parallel
[assembly: Parallelizable(ParallelScope.Fixtures)]

// Set the maximum number of parallel workers
// Uses processor count as default, but can be overridden
// For UI tests, you may want to limit this to avoid resource contention
[assembly: LevelOfParallelism(level: 4)]
