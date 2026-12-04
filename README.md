# C# Windows Forms: Contact Details(Serialization PT. 3)

This is a C# Windows Forms App that saves contact details of a user to an .xml local file using XML Serialization.

## Features
* Captures contact details of a user via textboxes.
* `Contact object` is created to wrap the user inputs together. 
* Serializes the `Contact object` to an .xml file using `Xml Serializer` and `FileStream` objects via clicking the **Serialize** button.
* Deserialize the serialized objects from the local file to live objects in the memory using the `.Deserialize()` method and the `FileStream` object.
* Clicking the **Deserialize** button displays the reconstructed objects on a rich textbox.

## Tech Stack
* **Language:** C#
* **Framework:** .NET Framework (Windows Forms)
* **IDE:** Visual Studio

## How to Run This Code
1. Click the green **Code** button and download the ZIP file, or clone the repository.
2. Extract the folder and open the `.sln` (Solution) file using Visual Studio.
3. Ensure you have the **.NET desktop development** workload installed.
4. Press **Start** (or `F5`) in Visual Studio to run the application.

## Screenshots
<img width="684" height="429" alt="Screenshot 2026-12-04 230148" src="https://github.com/user-attachments/assets/bd6f65ac-a550-451d-bd81-7b6b775dea8f" />
<img width="681" height="428" alt="Screenshot 2026-12-04 230058" src="https://github.com/user-attachments/assets/cd530b30-d265-4d1e-9ad5-441d83dae32f" />
