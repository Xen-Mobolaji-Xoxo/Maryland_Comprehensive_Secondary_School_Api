Maryland Comprehensive Secondary School API


This project is a robust backend system designed to manage the complex operations of a large school. It handles everything from student academic records and teacher assignments to parent details and staff payroll, ensuring all data stays completely integrated.

A standout feature is the custom security tool I engineered to solve a major database bottleneck. Standard GUIDs are memory-heavy and slow down indexing. My solution stores core records as fast, high-performance integers in the database, but automatically flips them into unique, scrambled combinations of characters—obfuscating them from public view while maintaining lightning-fast search speeds.

To manage this transformation seamlessly, I integrated AutoMapper. The mapping profiles are configured with specialized logic to intercept data flow: incoming saves trigger the Extractor method to convert GUIDs back to integers before hitting the database, while outgoing queries immediately trigger the Generator to restore the masked format for the client.

The architecture is built on a custom Generic Repository Pattern utilizing asynchronous processing, AsNoTracking for memory efficiency, and structured constructor dependencies. This ensures clear separation between data access and business logic, supported by robust fluent API configurations in the DbContext.

Across the codebase, you will find dedicated controllers managing Classes, Sessions, Status updates, Subjects, and Terms, reflecting a comprehensive domain model that links parent details, staff payroll, and student continuous assessments into a unified system.

I spent two weeks perfecting the custom ID tool and a full month building out the core API. This is a massive work in progress that I had to pause to focus on my education.

To deploy this system on your machine, clone the repository, open the project in Visual Studio, update the connection string in the settings file to point to your local SQL Server instance with whichever database name you prefer, run the database update command to build the schema, and start the application.
