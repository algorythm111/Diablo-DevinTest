using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Xml.Linq;
using System.Xml.XPath;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.ClientData;
using NewRelic.Api.Agent;
using EM.BusinessLogic.CapControls.DataProcedures;

namespace EM.BusinessLogic.CapControls.ProcedureMapping
{
	public class ProcedureDependency
	{
		public class Procedure
		{
			public string Name { get; private set; }
			public ProcedureNames ProcedureName { get; private set; }
			public List<string> Dependencies { get; private set; }
			public List<string> Sources { get; private set; }
			public Procedure(string name, ProcedureNames procedureName, List<string> dependencies, List<string> sources)
			{
				Name = name;
				ProcedureName = procedureName;
				Dependencies = dependencies;
				Sources = sources;
			}
		}
		public class ClassDependency
		{
			public string Name { get; private set; }
			public List<string> Classes { get; private set; }
			public List<string> Procedures { get; private set; }
			public List<string> Tables { get; private set; }
			public ClassDependency(string name, List<string> classes, List<string> procedures, List<string> tables)
			{
				Name = name;
				Classes = classes;
				Procedures = procedures;
				Tables = tables;
			}
		}
		public class DataDependency
		{
			public Dictionary<ProcedureNames, ProcedureNames> Procedures { get; set; }
			public Dictionary<TableNames, TableNames> Tables { get; set; }
		}

		private const string DataSourceSubPath = "dataSources/dataSource";
		private const string AllDataSources = "//*/" + DataSourceSubPath;
		private const string DependencyAttr = "dependency";
		private const string DependencySubPath = "dependency";
		private const string ClassAttr = "class";
		private const string NameAttr = "name";
		private const string ProcedureAttr = "procedure";
		private const string Root = "/calls";
		private const string ClassElement = Root + "/class";
		private const string ClassDataSourcePath = ClassElement + "/" + DataSourceSubPath;
		private const string ClassDependencyElement = ClassElement + "/dependency";
		private const string ProcedureElement = Root + "/procedure";
		private const string ProcDataSourcePath = ProcedureElement + "/" + DataSourceSubPath;
		private const string ProcDependencyElement = ProcedureElement + "/dependency";
		private const string ClassByName = ClassElement + "[@" + NameAttr + "='{0}']";
		private const string ProcedureByName = ProcedureElement + "[@" + NameAttr + "='{0}']";
		private const string PropertySuffix = "Data";

		private Dictionary<ProcedureNames, Procedure> _procedures;
		private Dictionary<string, ProcedureNames> _procedureNameDictionary;
		private Dictionary<string, TableNames> _tableNameDictionary;
		private Dictionary<string, ClassDependency> _classDictionary;

		public ProcedureDependency()
			: this(true)
		{
		}

		/// <summary>
		/// Create an instance of ProcedureDependency
		/// </summary>
		/// <param name="validate">Only set to False when testing the XML</param>
		public ProcedureDependency(bool validate)
		{
			//	XML should only be parsed by XML validators and the constructor
			var xml = XDocument.Parse(ProcedureMap.calls);

			//	Convert the enums to dictionaries for lookups
			_procedureNameDictionary = System.Enum.GetValues(typeof(ProcedureNames))
				.Cast<ProcedureNames>()
				.ToDictionary(k => k.ToString(), v => v, StringComparer.OrdinalIgnoreCase);
			_tableNameDictionary = System.Enum.GetValues(typeof(TableNames))
				.Cast<TableNames>()
				.ToDictionary(k => k.ToString(), v => v, StringComparer.OrdinalIgnoreCase);
			if (validate && !CheckXmlValidity())
				throw new InvalidOperationException("Procedure Mapping has some validation failures");

			if (validate)
			{
				//	Put XML into a structure for faster access:

				//	Procedures:
				_procedures = xml.XPathSelectElements(ProcedureElement)
					.Select(e =>
					{
						var name = e.Attribute(NameAttr).Value;
						var dep = e.Elements(DependencySubPath).Select(d => d.Attribute(ProcedureAttr).Value).ToList();
						var src = e.XPathSelectElements(DataSourceSubPath).Select(ds => ds.Attribute(NameAttr).Value).ToList();
						return new Procedure(name, ProcedureNameToValue(name), dep, src);
					}).ToDictionary(k => ProcedureNameToValue(k.Name), v => v);

				//	Classes:
				_classDictionary = xml.XPathSelectElements(ClassElement)
					.Select(e =>
					{
						var name = e.Attribute(NameAttr).Value;
						var dep = e.Elements(DependencySubPath).Select(d =>
						{
							var attr = d.Attribute(ProcedureAttr) ?? d.Attribute(ClassAttr);
							return new { type = attr.Name.LocalName, value = attr.Value };
						}).ToList();
						var src = e.XPathSelectElements(DataSourceSubPath).Select(ds => ds.Attribute(NameAttr).Value).ToList();
						return new ClassDependency(
							name,
							dep.Where(d => d.type.Equals(ClassAttr)).Select(d => d.value).ToList(),
							dep.Where(d => d.type.Equals(ProcedureAttr)).Select(d => d.value).ToList(),
							src);
					}).ToDictionary(k => k.Name, v => v);
			}
		}

		/// <summary>
		/// Returns true if XML configuration is valid
		/// </summary>
		[Transaction]
		public bool CheckXmlValidity()
		{
			//	Check each so failures can be displayed in Output window
			bool pass = true;
			var xml = XDocument.Parse(ProcedureMap.calls);

			pass = CheckProcedureEnum(xml) && pass;
			pass = CheckTableEnum(xml) && pass;
			pass = CheckClassNames(xml) && pass;
			pass = CheckTableEnumToProperty(xml) && pass;
			pass = CheckClassDependenciesPresent(xml) && pass;
			pass = CheckProcDependenciesPresent(xml) && pass;
			pass = CheckDataSources(xml) && pass;
			pass = CheckDuplicates(xml) && pass;
			//pass = CheckUnusedEnums(xml) && pass; --- TODO:  Commenting this for now since some of the enums in tablesNames are not used in ENUM. Uncomment this and clean up.
			return pass;
		}

		[Trace]
		private bool CheckUnusedEnums(XDocument xml)
		{
			const string Message = @"*** Unused {0} enum entries

{1}
";
			bool pass = true;
			var procs = xml.XPathSelectElements(ProcedureElement).Select(e => e.Attribute(NameAttr).Value)
				.Distinct()
				.ToDictionary(k => k, v => 0);
			var sources = xml.XPathSelectElements(AllDataSources).Select(e => e.Attribute(NameAttr).Value)
				.Distinct()
				.ToDictionary(k => k, v => 0);

			var unusedProcs = _procedureNameDictionary
				.Where(kv => !kv.Value.In(ProcedureNames.AllData, ProcedureNames.NotFound) && !procs.ContainsKey(kv.Key))
				.Select(kv => kv.Value)
				.ToList();
			var unusedSrcs = _tableNameDictionary
				.Where(kv => !kv.Value.In(TableNames.NotFound) && !sources.ContainsKey(kv.Key))
				.Select(kv => kv.Value)
				.ToList();

			if (unusedProcs.Count > 0)
			{
				string message = string.Join("\r\n", unusedProcs);
				Debug.WriteLine(Message, typeof(ProcedureNames).Name, message);
				pass = false;
			}
			if (unusedSrcs.Count > 0)
			{
				string message = string.Join("\r\n", unusedSrcs);
				Debug.WriteLine(Message, typeof(TableNames).Name, message);
				pass = false;
			}

			return pass;
		}

		/// <summary>
		/// Returns true if every "class" entry is valid within the application
		/// </summary>
		[Trace]
		private bool CheckClassNames(XDocument xml)
		{
			var classes = xml.XPathSelectElements("calls/class").Select(e => e.Attribute("name").Value)
				.Where(n => Type.GetType(n) == null)
				.ToList();
			string missingClasses = string.Join("\r\n", classes);
			if (classes.Count > 0)
			{
				string message = @"*** Missing Classes

These items are listed as classes, but the class definition can't be found in the application.
*** NOTE: Check namespace and casing

{0}{1}";
				Debug.WriteLine(message, missingClasses, null);
			}
			return classes.Count == 0;
		}

		[Trace]
		private bool CheckDuplicates(XDocument xml)
		{
			const string Message = @"*** Duplicate {0} entries

{1}
";
			bool pass = true;

			var classes = xml.XPathSelectElements(ClassElement).ToList();
			//	Classes entered more than once
			var classDups = classes.Select(e => e.Attribute(NameAttr).Value)
				.GroupBy(g => g)
				.Select(g => new { g.Key, Count = g.Count() })
				.Where(g => g.Count > 1)
				.ToList();

			//	Dependencies entered more than once per class
			var classDepDups = classes
				.Select(e => new
				{
					Class = e.Attribute(NameAttr).Value,
					Dependency = e.XPathSelectElements(DependencySubPath).Select(de => (de.Attribute(ProcedureAttr) ?? de.Attribute(ClassAttr)).Value)
				})
				.SelectMany(item => item.Dependency, (item, dependency) => new { item.Class, dependency })
				.GroupBy(g => new { g.Class, g.dependency })
				.Select(g => new { g.Key, Count = g.Count() })
				.Where(g => g.Count > 1)
				.ToList();

			//	Tables/views entered more than once per class
			var classSrcDups = classes
				.Select(e => new
				{
					Class = e.Attribute(NameAttr).Value,
					source = e.XPathSelectElements(DataSourceSubPath).Select(de => de.Attribute(NameAttr).Value)
				})
				.SelectMany(item => item.source, (item, source) => new { item.Class, source })
				.GroupBy(g => new { g.Class, g.source })
				.Select(g => new { g.Key, Count = g.Count() })
				.Where(g => g.Count > 1)
				.ToList();

			var procs = xml.XPathSelectElements(ProcedureElement).ToList();
			//	Procedures entered more than once
			var procDups = procs.Select(e => e.Attribute(NameAttr).Value)
				.GroupBy(g => g)
				.Select(g => new { g.Key, Count = g.Count() })
				.Where(g => g.Count > 1)
				.ToList();

			//	Dependencies entered more than once per procedure
			var procDepDups = procs
				.Select(e => new
				{
					Class = e.Attribute(NameAttr).Value,
					Dependency = e.XPathSelectElements(DependencySubPath).Select(de => de.Attribute(ProcedureAttr).Value)
				})
				.SelectMany(item => item.Dependency, (item, dependency) => new { procedure = item.Class, dependency })
				.GroupBy(g => new { g.procedure, g.dependency })
				.Select(g => new { g.Key, Count = g.Count() })
				.Where(g => g.Count > 1)
				.ToList();

			//	Tables/views entered more than once per procedure
			var procSrcDups = procs
				.Select(e => new
				{
					Class = e.Attribute(NameAttr).Value,
					source = e.XPathSelectElements(DataSourceSubPath).Select(de => de.Attribute(NameAttr).Value)
				})
				.SelectMany(item => item.source, (item, source) => new { procedure = item.Class, source })
				.GroupBy(g => new { g.procedure, g.source })
				.Select(g => new { g.Key, Count = g.Count() })
				.Where(g => g.Count > 1)
				.ToList();

			//	Display all failures
			if (classDups.Count > 0)
			{
				Debug.WriteLine(Message, ClassElement, string.Join("\r\n", classDups));
				pass = false;
			}
			if (classDepDups.Count > 0)
			{
				Debug.WriteLine(Message, ClassDependencyElement, string.Join("\r\n", classDepDups));
				pass = false;
			}
			if (classSrcDups.Count > 0)
			{
				Debug.WriteLine(Message, ClassDataSourcePath, string.Join("\r\n", classSrcDups));
				pass = false;
			}
			if (procDups.Count > 0)
			{
				Debug.WriteLine(Message, ProcedureElement, string.Join("\r\n", procDups));
				pass = false;
			}
			if (procDepDups.Count > 0)
			{
				Debug.WriteLine(Message, ProcDependencyElement, string.Join("\r\n", procDepDups));
				pass = false;
			}
			if (procSrcDups.Count > 0)
			{
				Debug.WriteLine(Message, ProcDataSourcePath, string.Join("\r\n", procSrcDups));
				pass = false;
			}

			return pass;
		}

		/// <summary>
		/// Ensure every table enum entry has a "Data" property
		/// </summary>
		[Trace]
		private bool CheckTableEnumToProperty(XDocument xml)
		{
			var type = typeof(AllClientData);
			var properties = type.GetProperties().Select(p => p.Name).ToDictionary(k => k);
			var items = System.Enum.GetNames(typeof(TableNames)).Where(n => !n.Equals(TableNames.NotFound.ToString()) && !properties.ContainsKey(n + PropertySuffix)).ToList();
			string missingProperties = string.Join("\r\n", items);
			if (items.Count > 0)
			{
				string message = @"*** Missing Table properties

These items do not have a data property in {0}.

{1}";
				Debug.WriteLine(message, type.FullName, missingProperties);
			}
			return items.Count == 0;
		}

		/// <summary>
		/// Ensure every table (dataSource) listed has an enum entry
		/// </summary>
		[Trace]
		private bool CheckTableEnum(XDocument xml)
		{
			var type = typeof(TableNames);
			var tables = xml.XPathSelectElements(ProcDataSourcePath).Select(e => e.Attribute(NameAttr).Value)
				.Where(table => TableNameToValue(table) == TableNames.NotFound).ToList();
			string missingEnums = string.Join("\r\n", tables);
			if (tables.Count > 0)
			{
				string message = @"*** Missing Table Enums

These items do not have an enum entry in {0}.

{1}";
				Debug.WriteLine(message, type.FullName, missingEnums);
			}
			return tables.Count == 0;
		}

		/// <summary>
		/// Ensure every procedure and dependency has an enum entry
		/// </summary>
		[Trace]
		private bool CheckProcedureEnum(XDocument xml)
		{
			var type = typeof(ProcedureNames);
			var procs = xml.XPathSelectElements(ProcedureElement).Select(e => e.Attribute(NameAttr).Value)
				.Union(xml.XPathSelectElements(ProcDependencyElement).Select(e => e.Attribute(ProcedureAttr).Value))
				.Where(proc => ProcedureNameToValue(proc) == ProcedureNames.NotFound).ToList();
			string missingEnums = string.Join("\r\n", procs);
			if (procs.Count > 0)
			{
				string message = @"*** Missing Procedure Enums

These items do not have an enum entry in {0}.

{1}";
				Debug.WriteLine(message, type.FullName, missingEnums);
			}
			return procs.Count == 0;
		}

		/// <summary>
		/// Ensure every procedure dependency is also listed as a procedure
		/// </summary>
		[Trace]
		private bool CheckProcDependenciesPresent(XDocument xml)
		{
			var dep = xml.XPathSelectElements(ProcDependencyElement).Select(e => e.Attribute(ProcedureAttr).Value)
				.Where(proc => xml.XPathSelectElement(string.Format(ProcedureByName, proc)) == null).ToList();
			string missingDependencies = string.Join("\r\n", dep);
			if (dep.Count > 0)
			{
				string message = @"*** Missing Dependencies

These items are listed as dependencies and do not have a <procedure> entry in the XML file.

{0}{1}";
				Debug.WriteLine(message, missingDependencies, null);
			}
			return dep.Count == 0;
		}

		/// <summary>
		/// Ensure every procedure dependency is also listed as a procedure
		/// </summary>
		[Trace]
		private bool CheckClassDependenciesPresent(XDocument xml)
		{
			var procs = xml.XPathSelectElements(ProcedureElement).Select(e => e.Attribute(NameAttr).Value).Distinct().ToDictionary(k => k, v => 0);
			var classes = xml.XPathSelectElements(ClassElement).Select(e => e.Attribute(NameAttr).Value).Distinct().ToDictionary(k => k, v => 0);

			var missing = xml.XPathSelectElements(ClassDependencyElement)
				.Select(e => new { name = e.FirstAttribute.Name.ToString(), value = (e.Attribute(ProcedureAttr) ?? e.Attribute(ClassAttr)).Value })
				.Where(dep => dep.name.Equals(ProcedureAttr)
							? !procs.ContainsKey(dep.value)
							: !classes.ContainsKey(dep.value))
				.ToList();
			string missingDependencies = string.Join("\r\n", missing);
			if (missing.Count > 0)
			{
				string message = @"*** Missing Dependencies

These items are listed as dependencies and do not have a <procedure> or <class> entry in the XML file.

{0}{1}";
				Debug.WriteLine(message, missingDependencies, null);
			}
			return missing.Count == 0;
		}

		/// <summary>
		/// Ensure every table (DataSource) has a property in AllClientData
		/// </summary>
		/// <returns></returns>
		[Trace]
		private bool CheckDataSources(XDocument xml)
		{
			var type = typeof(AllClientData);
			var properties = type.GetProperties().Select(p => p.Name).ToDictionary(k => k);
			var sources = xml.XPathSelectElements(ProcDataSourcePath).Select(e => e.Attribute(NameAttr).Value)
				.Where(n => !properties.ContainsKey(n + PropertySuffix))
				.Distinct()
				.OrderBy(n => n)
				.ToList();
			string missingSources = string.Join("\r\n", sources);
			if (sources.Count > 0)
			{
				string message = @"*** Missing Sources

These items do not have a ""Table"" property in {0}.
(e.g. The ""DebtIssue"" table in the database must have a ""DebtIssueData"" property in {0}.)

{1}";
				Debug.WriteLine(message, type.Name, missingSources);
			}
			return sources.Count == 0;
		}

		/// <summary>
		/// Returns a Procedure entry
		/// </summary>
		/// <param name="procedure">Procedure to get</param>
		[Transaction]
		public Procedure GetProcedure(ProcedureNames procedure)
		{
			if (_procedures == null)
				throw new InvalidOperationException("Method not available when XML validation is disabled.");
			return _procedures[procedure];
		}

		/// <summary>
		/// Returns the enum Value for the specified string
		/// </summary>
		/// <param name="procName">Procedure Name</param>
		/// <returns>enum Value or NotFound</returns>
		[Transaction]
		public ProcedureNames ProcedureNameToValue(string procName)
		{
			return _procedureNameDictionary.ContainsKey(procName) ? _procedureNameDictionary[procName] : ProcedureNames.NotFound;
		}

		/// <summary>
		/// Returns the enum Value for the specified string
		/// </summary>
		/// <param name="tableName">Table Name</param>
		/// <returns>enum Value or NotFound</returns>
		[Transaction]
		public TableNames TableNameToValue(string tableName)
		{
			return _tableNameDictionary.ContainsKey(tableName) ? _tableNameDictionary[tableName] : TableNames.NotFound;
		}

		/// <summary>
		/// Get a delimited string of the required tables for a procedure
		/// </summary>
		/// <param name="procedure">Procedure to check</param>
		/// <param name="delimiter"></param>
		/// <returns>delimited string</returns>
		[Transaction]
		public string GetTablesNeeded(ProcedureNames procedure, string delimiter)
		{
			return string.Join(delimiter, GetTablesNeeded(procedure));
		}

		/// <summary>
		/// Get a List of required tables for a procedure
		/// </summary>
		/// <param name="procedure">Procedure to check</param>
		/// <returns></returns>
		[Transaction]
		public List<string> GetTablesNeeded(ProcedureNames procedure)
		{
			return GetFullStack(procedure).Values
				.SelectMany(ds => ds.Sources)
				.Distinct(StringComparer.Ordinal)
				.ToList();
		}

		[Transaction]
		public DataDependency GetDataDependenciesByClass(Type classType)
		{
			var tables = new Dictionary<TableNames, TableNames>();
			var procs = new Dictionary<ProcedureNames, ProcedureNames>();

			var classes = GetClassStack(classType.FullName);

			foreach (var kv in classes)
			{
				//	Get the tables needed for the class
				kv.Value.Tables.Select(t => TableNameToValue(t))
					.Where(t => !tables.ContainsKey(t)).Distinct().ToList()
					.ForEach(t => tables.Add(t, t));
				//	Get the procedures needed for the class
				kv.Value.Procedures.Select(p => ProcedureNameToValue(p))
					.Where(p => !procs.ContainsKey(p)).Distinct().ToList()
					.ForEach(p => procs.Add(p, p));
			}
			return new DataDependency() { Procedures = procs, Tables = tables };
		}

		[Transaction]
		public List<TableNames> GetTablesNeeded(Type classType)
		{

			var dataDep = GetDataDependenciesByClass(classType);

			var tables = dataDep.Tables;
			var procs = dataDep.Procedures;

			//	Add the tables from the procs
			procs.Keys.ToList().ForEach(p =>
			{
				GetTablesNeeded(p).Select(t => TableNameToValue(t))
					.Where(t => !tables.ContainsKey(t)).Distinct().ToList()
					.ForEach(t => tables.Add(t, t));
			});

			return tables.Keys.ToList();
		}

		[Trace]
		private Dictionary<string, ClassDependency> GetClassStack(string className)
		{
			var classes = new Dictionary<string, ClassDependency>(StringComparer.Ordinal);

			//	Must declare as null, THEN assign for recursion
			Action<ClassDependency> classRecursion = null;
			classRecursion = cd =>
			{
				var name = cd.Name;
				//	Don't process if we have already
				if (classes.ContainsKey(name))
					return;
				//	Add this element and find its dependencies
				classes.Add(name, cd);
				//	Only get the ones we haven't processed
				var deps = cd.Classes.Where(d => !classes.ContainsKey(d));
				if (deps.Any())
					deps.Select(n => _classDictionary[n]).ToList()
						.ForEach(p => classRecursion(p));
			};
			classRecursion(_classDictionary[className]);
			return classes;
		}

		/// <summary>
		/// Get the call stack for the passed procedure
		/// </summary>
		/// <param name="procedure">Procedure to check</param>
		/// <returns></returns>
		[Transaction]
		public List<Procedure> GetCallStack(ProcedureNames procedure)
		{
			return GetFullStack(procedure).Values.ToList();
		}

		//	Iterate through the call stack to get dependencies
		[Trace]
		private Dictionary<ProcedureNames, Procedure> GetFullStack(ProcedureNames procedure)
		{
			var procElements = new Dictionary<ProcedureNames, Procedure>();

			//	Must declare as null, THEN assign for recursion
			Action<Procedure> dependencyRecursion = null;
			dependencyRecursion = proc =>
			{
				var name = proc.ProcedureName;
				//	Don't process if we have already
				if (procElements.ContainsKey(name))
					return;
				//	Add this element and find its dependencies
				procElements.Add(name, proc);
				//	Only get the ones we haven't processed
				var deps = proc.Dependencies.Where(d => !procElements.ContainsKey(ProcedureNameToValue(d)));
				if (deps.Any())
					deps.Select(n => GetProcedure(ProcedureNameToValue(n))).ToList()
						.ForEach(p => dependencyRecursion(p));
			};

			dependencyRecursion(GetProcedure(procedure));
			return procElements;
		}
	}
}
