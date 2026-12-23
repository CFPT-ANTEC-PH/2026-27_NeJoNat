using Microsoft.VisualStudio.TestTools.UnitTesting;

// Les tests sont indépendants les uns des autres : ils peuvent tourner en parallèle
[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]
