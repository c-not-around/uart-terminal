# UART Terminal

Software for interacting with devices via a serial port.

## Capabilities
  * Custom port baudrate list. Is specified in the settings file `settings.txt`
  * Received/sent data is highlighted in different colors. This can be configured in the settings file.
  * Display mode
    - `Text`
    - `Hex`
  * `Auto scroll` — automatic scrolling when data is added 
  * Various character encodings in `Text` mode
    - `ANSI`
    - `ASCII`
    - `UTF-8`
    - `CP-1251`
  * Display mode for control and non-printable characters in `Text` mode
    - `Plain` — Control characters perform their function; non-printable characters are ignored.
    - `Badges` — Displaying control and non-printable characters as their names, with a highlighted background — similar to `Notepad++`
    - `Escape` — Displaying control and non-printable characters as their escape sequences
  * Entering control characters, non-printable characters, or any arbitrary bytes — via their escape codes — into an input field
  * Option `Auto Clear` — Automatic clearing of the data input field upon submission
  * Option `Save Histroy` — Save sent data to a file
  * Option `Add CRC16` — Adding a CRC16 (Modbus) checksum when sending data

![screen](https://github.com/user-attachments/assets/a1bbc728-45e4-4b75-b9f1-6ce412db08ba)
![screen](https://github.com/user-attachments/assets/4eb2ab8c-a5ab-4b2f-8a82-2a2cc0c6c53c)
