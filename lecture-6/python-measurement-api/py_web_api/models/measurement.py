from decimal import Decimal

from pydantic import AwareDatetime, BaseModel, ConfigDict, Field, field_serializer


class Measurement(BaseModel):
    model_config = ConfigDict(validate_by_name=True, serialize_by_alias=True)

    device_id: str = Field(alias="deviceId")
    value: Decimal
    unit: str = Field(min_length=1)
    timestamp: AwareDatetime

    @field_serializer("value", when_used="json")
    def serialize_value(self, value: Decimal) -> float:
        return float(value)