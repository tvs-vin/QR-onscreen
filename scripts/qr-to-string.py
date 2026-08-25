#
# This script takes an input (directory or file path) 
# and outputs the value the QR code contains as a string
#

from pyzbar import pyzbar
import typing as typing
import PIL as PIL

from typing import Optional
from PIL import Image


def test_run(input_path:Optional[str] = None) -> str:
    # Tests the functionality of the script, by manually defining all input values
    if input_path is None:
        input_path = input("Please enter the path to the input file or directory: ")
        if input_path == "":
            input_path = R"S:\Git\QR-onscreen\tests\tvs-vin_github_mainpage.png"
    
    image = Image.open(input_path)
        
    decoded_image = pyzbar.decode(image)

if(__name__ == "__main__"):
    test_run()
    