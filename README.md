<p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" alt="Dark mode" srcset="https://github.com/user-attachments/assets/b425c224-c27e-47de-a9e6-19ffcf94da0c" >
      <img width="600" height="120" alt="Light mode" src="https://github.com/user-attachments/assets/8186bf89-38bc-4ac7-97dc-c91d7a2f25d0" />  
    </picture>
</p>

# .NET App interactivity with Ms Access Cross Platform

This project demonstrates how to create a .NET application that interacts with Microsoft Access databases on Windows and Linux using UCanAccess driver.

Normally, developers would use OLEDB or ODBC drivers to connect to Access databases. But these drivers are not available on Linux. They probably can read from this database (using mdb-tools for example), but they cannot write to it. UCanAccess is a pure Java JDBC driver that allows both reading and writing to Access databases.

## Prep UCanAccess Library

UCanAccess is a Java library, we use IKVM to convert the Jar library into a .dll file. [IKVM](https://ikvm.org/) is a tool to convert Java bytecode into .NET assemblies.

Get UCanAccess from [SourceForge](https://sourceforge.net/projects/ucanaccess/files/). Download the latest bin release. For example: `UCanAccess-5.0.1.bin.zip`. While the latest development now happens on GitHub: [spannm/ucanaccess](https://github.com/spannm/ucanaccess), I got issue when using their latest binaries (probably they compile the project using newer Java version that is not compatible with IKVM? Idk). So I recommend using the release from SourceForge.

Extract the zip file. You should see the following structure:
```shell
fareez@First-Fortress:/mnt/d/Downloads/UCanAccess-5.0.1.bin$ tree
.
├── console.bat
├── console.sh
├── copyright.txt
├── lib
│   ├── commons-lang3-3.8.1.jar
│   ├── commons-logging-1.2.jar
│   ├── hsqldb-2.5.0.jar
│   └── jackcess-3.0.1.jar
├── licenses
│   ├── apache-license-2.0.txt
│   ├── hsqldb_lic.txt
│   ├── hypersonic_lic.txt
│   ├── lgpl-2.1.txt
│   └── licenses.txt
├── loader
│   └── ucanload.jar
├── ucanaccess-5.0.1.jar
└── version.txt

4 directories, 15 files
```
Before let IKVM translate our JARs file into DLL, we need to merge the JARs into one Jar. So we end up with only one DLL file to manage later in the codebase. You can use `wsl` to run the commands below. Install JDK if not already `sudo apt install default-jdk`.
```shell
mkdir merged && cd merged && jar xf ../ucanaccess-5.0.1.jar && jar xf ../loader/ucanload.jar && for j in ../lib/*.jar; do jar xf "$j"; done && jar cf ../ucanaccess-all.jar . && cd .. && rm -rf merged
```
The file `ucanaccess-all.jar` is produced.

## Prep .NET App

Install [IKVM](https://www.nuget.org/packages/ikvm/) Nuget package to your .NET project.

```
PM> Install-Package ikvm
```

Add the [`ucanaccess-all.jar`](NetUCanAccessApp/UCanAccessBin/UCanAccess-5.0.1.bin/ucanaccess-all.jar) file to your project and reference it in the `.csproj` file. 

```xml
<ItemGroup>
    <IkvmReference Include="UCanAccessBin\UCanAccess-5.0.1.bin\ucanaccess-all.jar">
        <AssemblyName>ucanaccess</AssemblyName>
        <AssemblyVersion>5.0.1.0</AssemblyVersion>
        <AssemblyFileVersion>5.0.1.0</AssemblyFileVersion>
    </IkvmReference>
</ItemGroup>
```
Build the project. You should see `ucanaccess.dll` in the output folder.

<img width="396" height="499" alt="ucanaccess-generated-dll" src="https://github.com/user-attachments/assets/1a1928da-1ca7-4f65-a432-7b7a72f25cf9" />

## Using it

You should see the codebase on how I initialize the library and connect to Access database. See [Program.cs](NetUCanAccessApp/Program.cs) and [AccessExporter.cs](NetUCanAccessApp/Lib/AccessExporter.cs) for more details. Nevertheless, here is simple code to connect to the Acccess file.

```csharp
// Load ucanaccess dll
ikvm.runtime.Startup.addBootClassPathAssembly(System.Reflection.Assembly.Load("ucanaccess"));
java.lang.Thread.currentThread().setContextClassLoader(java.lang.ClassLoader.getSystemClassLoader());

// Load driver
java.lang.Class.forName("net.ucanaccess.jdbc.UcanaccessDriver");

// Connect database
var connectionString = "jdbc:ucanaccess://path/to/your/database.mdb";
var connection = java.sql.DriverManager.getConnection(connectionString);
```

That's how you call Java code from .NET.

## Results

Run on Windows (ran directly):

<img width="1376" height="349" alt="Screenshot 2026-04-25 171936" src="https://github.com/user-attachments/assets/936a249a-51fb-4fec-b8e3-73f9c905ba13" />

Run on Linux (using Docker):

<img width="890" height="198" alt="Screenshot 2026-04-25 172043" src="https://github.com/user-attachments/assets/f1eafd0b-62df-4983-8a88-331d066fd2fb" />

Run on macos (ran directly):

<img width="1002" height="262" alt="Screenshot 2026-04-25 at 11 47 26 PM" src="https://github.com/user-attachments/assets/5ff1b7ea-43c9-4dc2-8f60-8c90ab536600" />

All platforms produce the same result. The application can read and write to the Access database on all platforms without any issues.

<img width="1014" height="191" alt="Screenshot 2026-04-25 172106" src="https://github.com/user-attachments/assets/edaa6281-f24e-4d42-a79b-be04a2897dd3" />
