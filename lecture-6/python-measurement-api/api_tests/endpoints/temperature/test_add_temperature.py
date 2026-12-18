from decimal import Decimal
from datetime import datetime, UTC

from api_tests.endpoints.temperature.api_test_base import ApiTestBase
from py_web_api.models.measurement import Measurement

class AddTemperatureTests(ApiTestBase):
    endpoint = "/api/measurements/temperature"

    async def test_should_return_201_when_measurement_is_valid(self):
        expected = Measurement( deviceId="test-device-1", value=Decimal(22.5), unit="°C",  timestamp=datetime.now(UTC))

        response = await self.client.post(self.endpoint, json=expected.model_dump(mode="json"))

        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.content, b"")


    async def test_should_return_400_when_measurement_is_invalid(self):
        expected = {
            "deviceId": "test-device",
            "value": 22.5,
            "unit": "",
            "timestamp": datetime.now(UTC).isoformat()
        }

        response = await self.client.post(self.endpoint, json=expected)

        self.assertEqual(response.status_code, 400)
        self.assertEqual(response.content, b"")