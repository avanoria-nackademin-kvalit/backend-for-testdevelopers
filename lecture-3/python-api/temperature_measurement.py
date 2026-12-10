from uuid import uuid4
from pydantic import BaseModel, Field

class TemperatureMeasurement(BaseModel):
    id: str = Field(default_factory=lambda: str(uuid4()))
    value: str = Field(pattern=r"\S")
    unit: str = Field(pattern=r"\S")