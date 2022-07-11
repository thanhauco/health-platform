#!/bin/bash
pg_dump -h localhost -U postgres PatientsDb > backup.sql