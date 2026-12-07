# CET 2007 ASSIGNMENT

The Login Security Monitoring System is a C# console-based application developed as part of the Systems Design and Development assignment.

The purpose of the system is to analyse login attempt data and identify potentially suspicious login activities that could indicate security threats.

The application processes login records stored in a JSON file and applies predefined security rules to detect unusual patterns , including repeated failed login attempts, successful logins following multiple failures, and excessive login attempts from a single IP address.

The system also allows users to search, sort and manage login attempt records,generate security alerts and produce a security report.

# 2. Technologies Used

~ Programming language : C#
~ Framework : .NET Framework 4.7.2
~ Development environment: Visual Studio
~ Data Storage: JSON
~ JSON Library: System.Text.Json
~ Testing Framework: MSTest
~ Version Control: Git and GitHub

# 3.System Features
# 3.1 Login Data Management

The system reads login attempt records from a JSON file( LoginAttempt.json)
Each login record contains:

~ Username
~ Timestamp
~ IP Address
~ Login success status

The application supports loading and saving login records. Exception handling is implemented to manage situations such as missing files, invalid JSON data and file access errors.

# 3.2 Security Analysis

The system analyses login activity using three predefined security rules:

1. Multiple failed login attempts
Identifies users who have experienced three or more unsuccessful login attempts.
2.Successdul Login After Failed Attempts
Identified users who have experienced three or more unsuccessful login attempts.
3.Excessive IP Address attempts
Identifies IP addresses associated with more than ten login attempts.
When suspicious activity is detected , the system generates security alerts to communicate the identified activity.

# 3.3 Security Alerts and Reporting
The application generates different types of security alerts depending on the detected activity.
These include:
~ Failed Login Alerts
~ Successful Login After Failures alerts
~ Excessive IP Alerts

The system uses a dedicated SecuirityAlertLogger class to manage security alert logging. Generated security alerts are also written to a text file named SecurityAlerts.txt, providing a record of detected suspicious activities.

# 3.4 Searching Login Records

Users can search login records using:
~ Username
~ IP Address
The system also handles unsuccessful searches by informing the user when no matching records are found.

# 3.5 Sorting Login Records

The application provides three sorting options to organise login records:
~ SortByTimestamp - sorts login attempts according to their timestamps.
~ SortByUsername - sorts login attempts according to usernames
~ SortByFailedAttempts - sorts login records according to failed login attempts

# 3.6 Input Validation

The application validates menu selections to prevent invalid user input from disrupting the system.
It handles invalid numerical and non-numerical entries and prevents searching and sorting when login data has not been loaded.

# 4. System Design and Design Decisions
 
The application was developed using object-oriented programming principles to improve modularity, maintainability and separation of responsiblities.

# 4.1 Object-Oriented Programming

The system uses classes to separate different responsibilities.
For example:

~ LoginAttempt represents individual login records
~ LoginDataManager manages loading and saving login data
~ LoginSecurityAnalyzer analyses login activity and identifies suspicious behaviour
~ LoginSearchManager handles searching functionality
~ LoginSortManager manages the organisation of login records
~ Alert classes represent different types of security notifications

This approach avoids placing all application functionality inside the main program class and makes the system easier to maintain and extend.

# 4.2 Encapsulation

Encapsulation is implemented by controlling access to class properties and constructors
For example, the LoginAttempt class restricts direct modification of its properties through private setters.
This helps protect the integrity of login records and ensures that objects are created and managed in a controlled manner.

# 4.3 Inheritance and polymorphism

Inheritance is used in the security alert structure
A base SecurityAlert class provides common alert information while specialised alert classes inherit from it
These include:
~ FailedLoginAlert
~ SuccessfulLoginAfterFailuresAlert
~ ExcessiveIPAlert
polymorphism is demonstrated through method overriding, allowing different alert types to provide their own implementation of the GetAlertMessage()method.

# 4.4. Design Patterns

Three design patterns were incorporated into the application

~ Factory pattern 
The factory pattern is used to create appropriate security alert objects based on the type of suspicious activity detected.
This separates alert creation from the security analysis process and reduces the need to instantiate different alert classes directly throughout the application.

~ Obsever Pattern
The observer pattern is used to notify subscribers when security alerts are generated . This separates the generation of alerts from the components responsible for receiving and displaying or recording notifications

~ Singleton Pattern
The Singleton Pattern is implemented in the SecurityAlertLogger class to ensure that only one shared instance of the logger is used throughout the application.

# 4.5 Exception Handling

Exception handling is implemented to improve the reliability of the application.
The system handles potential error associated with:
~ Missing JSON files
~ Malformed JSON data
~ Unauthorised file access
~ Input/Output errors
This prevents common file-handling problems from causing unexpected application termination

# 5. Testing

The application was tested using MSTest to verify that individual components behave as expected.

Testing covered:
~ Loading and saving JSON login records
~ Handling missing and malformed JSON files
~ Detecting multiple failed login attempts
~ Detecting successful logins following failed attempts
~ Identifying excessive IP address attempts
~ Searching by username and IP address
~ Handling searches with no matching results
~ Sorting login records
~ Handling empty datasets

The unit test suite contains eight tests, all of which passed successfully.

# 6. Conclusion

The Login Security Monitoring System demonstrated the application of object-oriented programming, software design principles and established design patterns in developing a modular C# application.
It provides functionality for managing login records, identifying potentially suspicious login behaviour, generating security alerts and producing reports.
The project also demonstrates the importance of exception handling, input validation and unit testing when developing reliable software systems.





















































