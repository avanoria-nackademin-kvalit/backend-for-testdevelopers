from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware

app = FastAPI()

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_methods=["*"],
    allow_headers=["*"]
)

@app.get("/api/temperature/outside/latest")
def get_outside_temperature():
    return {
        "value": 0.5,
        "unit": "°C",
        "timestamp": "2026-12-11T09:00:00+01:00"
    }

@app.get("/api/temperature/inside/latest")
def get_inside_temperature():
    return {
        "value": 23.5,
        "unit": "°C",
        "timestamp": "2026-12-11T09:00:00+01:00"
    }

@app.get("/api/humidity/inside/latest")
def get_inside_humidity():
    return {
        "value": 27,
        "unit": "%",
        "timestamp": "2026-12-11T09:00:00+01:00"
    }

@app.get("/api/pressure/inside/latest")
def get_inside_pressure():
    return {
        "value": 1010,
        "unit": "pHa",
        "timestamp": "2026-12-11T09:00:00+01:00"
    }